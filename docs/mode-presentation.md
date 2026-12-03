# Mode présentation (Étudiant 5)

Le diaporama s'ouvre avec **F5** (depuis le début) ou **Maj+F5** (depuis la
diapositive sélectionnée), depuis la barre de titre, le ruban ou le menu Fichier.

## Fichiers

| Fichier | Rôle |
| ------- | ---- |
| `UI/Views/PresentationWindow.xaml` et `.cs` | fenêtre plein écran : navigation, mode présentateur, pointeur laser |
| `UI/ViewModels/PresentationModeViewModel.cs` | état du diaporama : diapositive courante, minuterie, options |
| `UI/PresentationMode/LaserPointer.cs` | point rouge lumineux qui suit la souris |
| `UI/Slideshow/SlideshowWindow.xaml.cs` | `SlideTransitionEngine` et `ElementAnimationEngine` réutilisés |
| `UI/MainWindow.Slideshow.cs` | ouvre `PresentationWindow` et lui transmet les diapositives |

La fenêtre est en plein écran (`WindowStyle=None`, `WindowState=Maximized`), sans
barre d'outils : la diapositive est affichée dans un `Viewbox` qui la met à
l'échelle de l'écran en gardant ses proportions (960 x 540).

## Navigation

| Touches | Action |
| ------- | ------ |
| `→`, `↓`, `Espace`, `Entrée`, `Page suivante`, clic | diapositive suivante |
| `←`, `↑`, `Retour arrière`, `Page précédente` | diapositive précédente |
| `Home` / `Fin` | première / dernière diapositive |
| `Échap` | quitter le diaporama |

Après la dernière diapositive, « suivante » ferme le diaporama. Les clics sur la
diapositive ne sélectionnent jamais un élément : les visuels sont rendus non
cliquables pendant le diaporama.

## Transitions et animations

La transition de chaque diapositive (`Transition.Type`, `DurationMs`, `Direction`)
est jouée à son arrivée par `SlideTransitionEngine` (fondu, balayage, poussée,
fractionnement, révéler, couvrir, zoom, rotation). Les animations d'éléments
(`ElementAnimation`) sont jouées ensuite, dans l'ordre des calques.

Changer de diapositive annule les animations en cours (`CancellationToken`), ce
qui évite les scintillements et les superpositions.

## Mode présentateur

La touche **P** affiche le mode présentateur dans la même fenêtre :

- la diapositive courante à gauche ;
- la minuterie (elle démarre à l'ouverture du diaporama) ;
- le numéro « Diapositive n / total » ;
- l'aperçu de la diapositive suivante (masqué sur la dernière).

| Touches | Action |
| ------- | ------ |
| `P` | afficher / masquer le mode présentateur |
| `T` | mettre la minuterie en pause ou la reprendre |
| `R` | remettre la minuterie à zéro |

La minuterie s'arrête à la fermeture de la fenêtre.

## Pointeur laser

La touche **L** affiche un point rouge lumineux qui suit la souris, sur un calque
transparent au-dessus de la diapositive. Le calque ne capte aucun clic : on peut
continuer à avancer dans le diaporama avec le pointeur affiché.
