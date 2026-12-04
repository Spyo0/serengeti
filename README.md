# Serengeti

Plateforme de marché simulé du projet Mindplugg. La V1 couvre le carnet d’ordres par symbole, le moteur de matching et l’API gRPC des banques.

## Conception

- [Champs communs et signatures](Conception/Champs-communs-et-signatures.md)
- [Décomposition des composants](Conception/Decomposition-composants.md)
- [Diagramme de classes](Conception/SerengetiClassDiagram.svg) et [cas d’utilisation](Conception/useCaseDiagram.svg)
- Séquences de [soumission](Conception/SequencDiagram/orderSequenceDiagram.svg), [annulation et remplacement](Conception/SequencDiagram/amendCancelOrderSequenceDiagram.svg) et [clôture](Conception/SequencDiagram/sessionCloseSequenceDiagram.svg)
- [États d’un ordre](Conception/orderStateDiagram.svg)
- [Tableau Linear du projet](https://linear.app/projet-serengeti/project/serengeti-projet-mindplugg-7ef163595a49/view/suivi-des-binomes-d390abb89974)

## Travail en équipe

Les trois binômes travaillent sur le carnet, le matching et gRPC. Partir de `main`, créer une branche par ticket Linear et ouvrir une pull request en indiquant le ticket et les tests effectués. Les champs et signatures du socle commun servent de référence pour relier les trois composants.
