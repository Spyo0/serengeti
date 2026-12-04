# Décomposition des composants de Serengeti

Le client WPF et les autres groupes utilisent l’API gRPC. Dans le backend C#, les responsabilités ci-dessous peuvent être implémentées sous forme de modules dans la même application.

## Traitement des ordres

```text
Client WPF / autres groupes
  → API gRPC
  → Admission des ordres → Comptes et réservations de séance
  → Journal des commandes → Moteur de matching et carnets par symbole
  → Événements d’ordres et d’exécution
      ├─ Comptes et réservations de séance
      ├─ Execution Core → Historique des trades
      ├─ Notifications aux participants
      ├─ Données de marché
      └─ Surveillance du marché
```

| Composant | Responsabilité |
| --- | --- |
| API gRPC | Expose les opérations de soumission, de modification, d’annulation et de consultation, ainsi que les notifications. Reconnaît l’émetteur à partir d’une identité vérifiée et résout le compte et le groupe côté serveur. `accountId` et `groupId` restent internes au backend. |
| Admission des ordres | Vérifie la séance, le symbole, le sens, la quantité et le prix. Demande au service de comptes de vérifier et de réserver les ressources avant l’entrée au carnet. Les seuils de fréquence et de prix sont à définir. |
| Comptes et réservations de séance | Tient le disponible par compte et par actif. Vérifie et réserve le cash ou les titres en une seule opération. Intègre les achats et ventes exécutés pour autoriser la réutilisation du cash et la revente le jour même. |
| Journal des commandes | Enregistre les commandes dans leur ordre de traitement pour permettre la reprise. |
| Moteur de matching et carnets | Apparie les ordres en mémoire selon la priorité prix-temps, avec un carnet par symbole. Publie les exécutions avec un `executionId` stable. |
| Execution Core et historique | Enregistre les exécutions en arrière-plan. Une exécution déjà enregistrée sous le même `executionId` est reconnue à la reprise. |
| Notifications | Informe chaque propriétaire des changements de statut de ses ordres. Une exécution génère une notification pour chacune des deux parties. |
| Données de marché | Diffuse par abonnement gRPC un carnet public anonyme, agrégé par prix. Le flux envoie une vue complète à l’abonnement, puis ses changements. Dans l’interface, chaque banque voit ses propres ordres en clair à partir de son flux privé. |
| Surveillance du marché | Observe les ordres, modifications, annulations et trades pour détecter des comportements à examiner. |

Tout prix théorique de référence affiché porte la mention **« Prix théorique indicatif et non exécutable. »** Il est présenté séparément des prix issus du carnet et des prix d’exécution. Le moteur apparie uniquement des ordres admis.

Le disponible se calcule par actif avec le solde d’ouverture, la variation nette des exécutions de séance et les réservations des ordres ouverts. Une vérification de disponibilité qui dépend d’une exécution doit voir les effets de cette exécution. L’historique peut enregistrer le trade à son rythme.

Avant toute exécution, le moteur vérifie quelles contreparties l’ordre entrant atteindrait en suivant la priorité prix-temps, jusqu’à épuisement de sa quantité ou jusqu’à sa limite de prix. S’il devait atteindre un ordre du même groupe, il annule l’ordre entrant dans son intégralité avec un motif explicite, libère sa réserve et informe son émetteur. Les ordres déjà au carnet conservent leur priorité et leur réservation. Une vente exige des titres disponibles sur le symbole concerné.

Chaque exécution prend le prix de l’ordre déjà au carnet. Pour la V1, un seul traitement métier applique les commandes dans l’ordre du journal, y compris entre symboles. Les comptes de séance intègrent les effets en mémoire avant la validation suivante. L’historique, les notifications et la publication du carnet consomment les événements en dehors de ce traitement.

Chaque symbole a deux `SortedDictionary<decimal, PriceLevel>`, avec les achats du prix le plus haut au plus bas et les ventes dans l’ordre inverse. Chaque niveau contient une file FIFO d’ordres. Une `LinkedList<Order>` et un dictionnaire indexé par identifiant d’ordre donnent accès directement au nœud à retirer. Le livre conserve la priorité même après une exécution partielle, et le moteur retire un niveau quand il devient vide.

Le serveur refuse une demande privée si l’émetteur ne correspond à aucun compte autorisé. Il utilise le compte reconnu pour limiter les modifications et annulations à ses propres ordres et lui adresser ses notifications.

Le moteur effectue l’annulation ou le remplacement sur le reliquat constaté au traitement. Pour un remplacement, il calcule le nouveau reliquat à partir du total demandé et du cumul exécuté, vérifie le croisement avec le même groupe avant de toucher à l’ancien ordre et vérifie la différence de réserve. Un succès applique le remplacement et l’ajustement de la réserve ensemble. Un refus conserve l’ancien ordre dans son état courant. L’accusé de réception confirme que la demande est journalisée. Le résultat métier est notifié après traitement. [Séquence d’annulation et de remplacement](SequencDiagram/amendCancelOrderSequenceDiagram.svg)

Le journal conserve l’ordre des commandes, l’heure d’admission, leur contenu et les identifiants attribués. Une soumission acceptée conserve aussi le résultat associé au couple compte et `requestId`. Après une panne, le marché restaure la dernière clôture validée et rejoue les commandes suivantes avant de reprendre les admissions. Les réservations sont reconstruites à partir de cette base. Les exécutions reprennent l’heure d’admission de la commande entrante comme heure de marché pour la V1, y compris dans le calcul du fixing. Le moteur dérive chaque `executionId` de la séance, du symbole, de la séquence de commande et du rang de l’exécution dans cette commande. L’historique utilise cet identifiant pour éviter une seconde écriture.

L’historique privé renvoie une `TradeView` pour chaque transaction du compte authentifié. Elle contient l’identifiant du trade, le symbole, le sens pour ce compte, le prix, la quantité et l’heure d’exécution. Le serveur conserve les deux ordres dans l’objet interne `Trade` pour le règlement.

Une coupure de la banque laisse ses ordres actifs. Les ordres peuvent s’exécuter pendant son absence. À la reconnexion, le flux privé commence par l’état courant de ses ordres et de ses trades de la séance, puis reprend avec les événements suivants à partir de cet état.

## Ouverture et clôture

[Séquence de clôture](SequencDiagram/sessionCloseSequenceDiagram.svg)

| Composant | Responsabilité |
| --- | --- |
| Market Scheduler | Démarre la préouverture à 8 h 55, déclenche le matching à 9 h et la clôture à 17 h 30. |
| Gestionnaire de séance | Restaure les soldes, les ordres ouverts et les réserves après vérification du règlement précédent. En préouverture, accepte les annulations des propriétaires. Les nouveaux ordres, les remplacements et le matching attendent l’ouverture. |
| Orchestrateur de clôture | Fige les nouvelles demandes, termine les commandes déjà admises, attend leurs exécutions, calcule le fixing sur le carnet encore disponible et prépare le report des ordres ouverts avant le règlement. |
| Fixing Calculator | Calcule par symbole la moyenne des prix d’exécution de la seconde moitié de la séance, pondérée par les quantités échangées. Pour une séance de 9 h à 17 h 30, la fenêtre commence à 13 h 15. Sans trade dans cette fenêtre, utilise le milieu du carnet exploitable, puis la clôture précédente ou le prix initial le premier jour. |
| Netting | Calcule le flux net de cash par compte et le flux net de titres par compte et par symbole, aux prix réellement exécutés. |
| Contrôles de règlement | Compare les flux nets aux compteurs de séance, vérifie la conservation du cash et des titres et contrôle que les soldes finaux couvrent les réserves reportées. |
| Registre central | Enregistre dans une seule transaction les soldes finaux, les coûts moyens, les ordres ouverts et leurs réserves, les fixings et la confirmation du règlement par séance. |
| Valorisation et PnL | Affiche le PnL réalisé sur les ventes du jour, à partir du prix de vente et du coût moyen pondéré d’acquisition par banque et par action, sans frais d’exchange. Affiche aussi le résultat de séance, qui mesure la variation de la valeur du portefeuille entre les deux clôtures, cash et titres aux fixings correspondants. Le premier jour, la référence est la valeur des dotations aux prix initiaux. |

Un achat recalcule le coût moyen avec les quantités détenues et achetées. Une vente utilise le coût moyen courant et laisse celui des titres restants inchangé. Le coût moyen est reporté avec les positions à la séance suivante. Le premier jour, le coût des titres attribués est leur prix initial.

Un ordre reporté garde son identifiant, son statut `OPEN` ou `PARTIALLY_FILLED`, son reliquat et sa priorité prix-temps. Sa réserve reste indisponible sur le solde d’ouverture. En préouverture, l’annulation est journalisée, retire le reliquat du carnet et libère la réserve. Le moteur termine les annulations admises avant de reprendre le matching. Pendant l’arrêt nocturne du serveur, la banque peut envoyer sa demande à partir du redémarrage.

À la clôture, le moteur annonce deux bornes par carnet. L’historique attend la dernière exécution et les comptes attendent leur dernier événement, qui peut être une annulation. Pour le repli du fixing, le milieu du carnet exige un meilleur achat et une meilleure vente avec un achat strictement inférieur à la vente. Après validation du règlement, le marché publie le fixing et l’état fermé. Si la publication est interrompue, les données persistées permettent de republier et de recalculer le résultat à la reprise sans appliquer le règlement une seconde fois.

## Décisions à prendre avec le groupe

- Contrat `.proto`, mécanisme de vérification de l’identité côté gRPC et format de la vue privée à la reconnexion. Le remplacement utilise la nouvelle quantité totale, exécutions déjà réalisées incluses.
- Seuils et actions des contrôles pré-trade et de la surveillance, emplacement commun où consulter les règles.
- Périmètre des appels de marge, rôle de « product search producer », contenu et responsable du XML, univers initial CAC 40 et signification de l’échéance notée 11/12.

Les règles de fixing et les contrôles de règlement proposés viennent du [retour de Nassim](<../Serengeti – Retour de conception.pdf>).
