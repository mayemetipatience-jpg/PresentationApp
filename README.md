# PresentationApp

[![CI](https://github.com/mayemetipatience-jpg/PresentationApp/actions/workflows/build.yml/badge.svg)](https://github.com/mayemetipatience-jpg/PresentationApp/actions/workflows/build.yml)

Application de présentation de type PowerPoint, développée en C# (.NET 10, WPF) par une équipe de 5 étudiants.

## Fonctionnalités

- Diapositives : ajouter, supprimer, dupliquer, réordonner
- Éléments : textes, formes, images, tableaux, graphiques (position, taille, rotation, couleurs, polices)
- Annuler / Refaire (Undo/Redo) sur toutes les actions d'édition
- Sauvegarde et ouverture de présentations au format JSON, sauvegarde de secours
- Thèmes et modèles de diapositives
- Export PDF et images PNG, fichiers récents
- Mode présentation plein écran avec transitions et animations, mode présentateur
  (minuterie, diapositive suivante, pointeur laser)
- Assistant de structure : un plan en texte devient des diapositives

## Technologie

- C# 12, .NET 10
- WPF (interface) avec le motif MVVM
- System.Text.Json (sauvegarde)
- xUnit (tests)
- Git et GitHub (branches, Pull Requests)

## Structure du projet

    src/
      PresentationApp.Core/    Modèle de données, Undo/Redo, services (sans WPF)
      PresentationApp.IO/      Sauvegarde, ouverture, export
      PresentationApp.UI/      Interface WPF (fenêtres, canevas, mode présentation)
      PresentationApp.Tests/   Tests automatiques
    docs/                      Documentation

## Installation

Prérequis : Visual Studio avec la charge de travail « Développement .NET Desktop » et le SDK .NET 10 ou plus récent.

    git clone https://github.com/mayemetipatience-jpg/PresentationApp.git
    cd PresentationApp
    dotnet build
    dotnet test
    dotnet run --project src/PresentationApp.UI

## L'interface (Étudiant 3)

La fenêtre principale ne fait qu'assembler des panneaux indépendants (motif MVVM) :

| Zone | Fichier | Rôle |
| ---- | ------- | ---- |
| Barre de titre | `MainWindow.xaml` | accès rapide : enregistrer, annuler, refaire, diaporama ; point cuivre = modifications non enregistrées |
| Ruban | `Views/ToolbarView.xaml` | onglets Fichier, Accueil, Insertion, Création, Transitions, Animations, Diaporama |
| Miniatures | `Views/SlidePanelView.xaml` | numéros, glisser-déposer, clic droit |
| Diapositive | `Canvas/SlideCanvas.cs` (Étudiant 2) | édition à la souris |
| Propriétés | `Views/PropertiesPanelView.xaml` | sections repliables ; format de la diapositive quand rien n'est sélectionné ; calques |
| Trieuse | `Views/TrieuseView.xaml` | toutes les diapositives en grille |

Les couleurs et les styles communs (palette violette, boutons, pastilles) sont dans
`Resources/RubanStyles.xaml` : on change une couleur à un seul endroit.

### Raccourcis clavier

| Touches | Action |
| ------- | ------ |
| Ctrl+N / Ctrl+O / Ctrl+S / Ctrl+Maj+S | nouveau, ouvrir, enregistrer, enregistrer sous |
| Ctrl+Z / Ctrl+Y | annuler, refaire |
| Ctrl+C / Ctrl+X / Ctrl+V / Suppr | copier, couper, coller, supprimer l'élément |
| Ctrl+M | nouvelle diapositive |
| F5 / Maj+F5 | diaporama depuis le début / depuis la diapositive actuelle |
| Home / Fin (diaporama) | première / dernière diapositive |
| P / L / T / R (diaporama) | mode présentateur, pointeur laser, pause, minuterie à zéro |
| Ctrl+F1 | replier ou déplier le ruban |
| Ctrl + molette | zoom sur la diapositive |
| Double-clic sur un graphique | modifier ses données |

## Le diaporama (Étudiant 5)

`F5` ouvre `Views/PresentationWindow.xaml` : plein écran, navigation au clavier
et à la souris, transitions et animations réglées dans le ruban.

- `P` : mode présentateur (minuterie, numéro de diapositive, aperçu de la suivante)
- `T` : pause ou reprise de la minuterie ; `R` : remise à zéro
- `L` : pointeur laser qui suit la souris
- `Échap` : quitter

## Assistant de structure (Étudiant 5)

Dans l'onglet **Création**, le bouton « Assistant de structure » transforme un
plan en texte en diapositives : une ligne ordinaire = un titre, une ligne qui
commence par `-`, `*` ou `•` = un point. Les diapositives sont ajoutées après la
sélection et `Ctrl+Z` les retire.

## Documentation et intégration continue

- [Mode présentation](docs/mode-presentation.md)
- [Assistant de structure](docs/assistant-structure.md)
- [Conventions de l'équipe](docs/conventions.md)

Le workflow `.github/workflows/build.yml` compile la solution et lance les tests
à chaque `push` et chaque Pull Request vers `main`.

## L'équipe

- Étudiant 1 : MAYEMETI PATIENCE, cheffe de projet, modèle de données, Undo/Redo, MainViewModel
- Étudiant 2 : SOH FOTSO, éditeur de canevas
- Étudiant 3 : DZALIL LOYD, interface principale et panneaux
- Étudiant 4 : TETSANG MEGANE, sauvegarde, export, thèmes et modèles
- Étudiant 5 : ABOUBAKAR ASSANE, mode présentation, transitions, documentation

## Travailler sur le projet

- Ne jamais coder directement sur `main`.
- Une branche par fonctionnalité (par exemple `feat/canvas-selection`).
- Une Pull Request relue par un autre membre avant la fusion.
- `dotnet build` et `dotnet test` doivent rester verts.
