# Conventions de l'équipe

## Branches

- On ne code jamais directement sur `main` : `main` doit toujours compiler et
  servir de version de démonstration.
- Une branche par fonctionnalité, au nom court et préfixé :
  - `feat/…` pour une fonctionnalité (`feat/diaporama-presentateur`) ;
  - `fix/…` pour une correction ;
  - `docs/…` pour la documentation et la CI.
- On met sa branche à jour avec `git merge origin/main` avant d'ouvrir la Pull
  Request, pour éviter les conflits de dernière minute.

## Commits

- Message court en français, au format `type(zone): résumé`, par exemple
  `feat(canvas): sélection d'un élément à la souris`.
- Un commit = une idée : on évite de mélanger une fonctionnalité et un correctif.
- On ne commite jamais `bin/`, `obj/`, les fichiers de projet utilisateur
  (`.user`) ni les fichiers personnels (PDF du sujet, captures d'écran).

## Pull Requests

- Base `main`, titre clair, courte description de ce qui a été fait et de ce qui a
  été vérifié.
- Au moins un relecteur, idéalement l'étudiant responsable du fichier touché.
- La CI (`.github/workflows/build.yml`) doit être verte : compilation de la
  solution et tests.
- Après approbation : « Squash and merge », puis suppression de la branche.
- En cas de conflit : `git status`, choisir entre les blocs `<<<<<<< HEAD` et
  `>>>>>>> origin/main`, lancer `dotnet build`, puis `git add`, `git commit`,
  `git push`. En cas de doute : `git merge --abort`.

## Fichiers partagés

- Un fichier a un propriétaire (voir le cahier de répartition) ; on prévient
  l'équipe avant de modifier un fichier partagé (`.sln`, `.csproj`, modèle du
  Core).
- `MainWindow.xaml` ne fait qu'assembler les panneaux : chaque panneau est un
  `UserControl` séparé.
- Les couleurs et styles communs sont dans `UI/Resources/RubanStyles.xaml` : on
  change une couleur à un seul endroit.

## Vérification locale

```bash
dotnet build PresentationApp.sln
dotnet test PresentationApp.sln
```
