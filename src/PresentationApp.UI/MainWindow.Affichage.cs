using System.Windows;
using System.Windows.Controls;

namespace PresentationApp.UI;

// Affichage de la zone de travail : panneaux masquables et redimensionnables.
public partial class MainWindow
{
    // Largeurs choisies par l'utilisateur, retrouvées quand on réaffiche un panneau
    private GridLength _largeurMiniatures = new(220);
    private GridLength _largeurProprietes = new(270);

    private void AffichagePanneaux_Change(object sender, RoutedEventArgs e)
    {
        if (!IsLoaded)
            return;

        AfficherPanneau(btnMiniatures.IsChecked == true, colonneMiniatures, separateurGauche,
                        panneauDiapositives, ref _largeurMiniatures, largeurMinimum: 150);
        AfficherPanneau(btnProprietes.IsChecked == true, colonneProprietes, separateurDroit,
                        panneauProprietes, ref _largeurProprietes, largeurMinimum: 230);
    }

    private static void AfficherPanneau(bool visible, ColumnDefinition colonne, GridSplitter separateur,
                                        FrameworkElement panneau, ref GridLength largeurRetenue, double largeurMinimum)
    {
        if (visible)
        {
            colonne.MinWidth = largeurMinimum;
            colonne.Width = largeurRetenue;
            panneau.Visibility = Visibility.Visible;
            separateur.Visibility = Visibility.Visible;
        }
        else
        {
            if (colonne.ActualWidth > 0)
                largeurRetenue = new GridLength(colonne.ActualWidth);
            colonne.MinWidth = 0;
            colonne.Width = new GridLength(0);
            panneau.Visibility = Visibility.Collapsed;
            separateur.Visibility = Visibility.Collapsed;
        }
    }
}
