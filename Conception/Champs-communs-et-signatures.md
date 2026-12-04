# Serengeti — Socle commun des trois binômes

## Champs communs

- `symbol` identifie l’action. `side` vaut `BUY` ou `SELL`.
- Les quantités sont entières. Les prix sont des chaînes décimales en gRPC (`"98.25"`) et des `decimal` en C#.
- La banque génère le `requestId`. Le serveur génère l’`orderId` et déduit le compte et le groupe de l’identité de la banque. Une nouvelle tentative avec le même `requestId` et le même contenu retourne le résultat initial.

## API gRPC

| Signature | Retour immédiat |
|---|---|
| `SubmitOrder(requestId, symbol, side, quantity, limitPrice)` | Admission acceptée avec `orderId`, ou motif de refus. |
| `AmendOrder(requestId, orderId, newTotalQuantity, newLimitPrice)` | Demande journalisée ou motif de refus. |
| `CancelOrder(requestId, orderId)` | Demande journalisée ou motif de refus. |
| `GetOrderBook(symbol)` | Carnet anonyme avec prix et quantité totale par niveau, côté achat et côté vente. |

Le résultat métier arrive après traitement et reprend le `requestId`. Un remplacement réussi renvoie les deux `orderId`. Le nouveau total demandé inclut les quantités déjà exécutées.

## Moteur et carnet

- Le moteur reçoit `Process(OrderCommand)` dans l’ordre du journal. La commande porte l’action, la séquence, l’heure d’admission, le `requestId`, les identifiants internes et les paramètres de l’ordre.
- Un ordre au carnet expose son identifiant, son compte, son groupe, son symbole, son sens, son prix limite, son reliquat et sa priorité.

| Signature du carnet | Rôle |
|---|---|
| `GetOrder(orderId) → Order?` | Retrouver un ordre actif. |
| `GetOrdersInPriorityOrder(side) → séquence d’ordres` | Lire les ordres dans l’ordre prix-temps. |
| `AddOrder(order)` / `RemoveOrder(orderId)` | Ajouter ou retirer un ordre. |
| `UpdateRemainingQuantity(orderId, remainingQuantity)` | Réduire le reliquat en conservant la priorité. |

Le moteur vérifie l’absence de croisement avec le même groupe avant d’exécuter au prix de l’ordre au carnet. Il publie chaque exécution avec son identifiant, le symbole, les deux identifiants d’ordre, le prix, la quantité et l’heure.
