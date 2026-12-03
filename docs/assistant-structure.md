# Assistant de structure (Étudiant 5)

L'assistant transforme un plan en texte en diapositives. Il s'ouvre par le bouton
**« Assistant de structure »** de l'onglet **Création** du ruban.

## Syntaxe du plan

| Ligne | Résultat |
| ----- | -------- |
| ligne ordinaire | titre d'une **nouvelle** diapositive |
| ligne qui commence par `-`, `*`, `•`, `–` ou `###` | point de la diapositive courante |
| ligne vide | ignorée |

Les marqueurs `#` et `##` devant un titre sont retirés (`## Partie 1` donne le
titre « Partie 1 »). Un plan qui commence par des points crée une diapositive
sans titre, qui ne contient que ces points.

## Exemple

```text
Application de présentation
- Objectif du projet
- Équipe de 5 étudiants

Démonstration
- Créer une diapositive
- Ajouter un texte, une forme, une image
- Lancer le diaporama

Conclusion
- Questions
```

Ce plan crée 3 diapositives : un titre (taille 32, gras) en haut, puis un texte à
puces (taille 20), positionnés sur la diapositive de 960 x 540.

## Ajout dans la présentation

Les diapositives sont insérées **après la diapositive sélectionnée** (ou à la fin
si rien n'est sélectionné). Chaque ajout passe par `AddSlideCommand`, donc
`Ctrl+Z` retire les diapositives créées et la présentation est marquée comme
modifiée.

## Fichiers

| Fichier | Rôle |
| ------- | ---- |
| `Core/Services/StructureAssistant.cs` | lecture du plan et création des diapositives (sans WPF) |
| `Tests/StructureAssistantTests.cs` | 8 tests sur l'analyse du plan et la création |
| `UI/Views/AssistantStructureWindow.xaml` et `.cs` | saisie du plan, aperçu du nombre de diapositives, plan d'exemple |
| `UI/MainWindow.Assistant.cs` | ajoute les diapositives avec l'historique Undo/Redo |
