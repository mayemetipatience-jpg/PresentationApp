using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace PresentationApp.UI;

// Affichage de la zone de travail : panneaux masquables et redimensionnables, zoom.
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

    // ---------- Zoom ----------

    private const double PasZoom = 10;

    // Zoom réellement affiché, même en mode « Ajusté » (la diapositive fait 960 pixels de large)
    private double ZoomActuel => vueDiapositive.ActualWidth > 0
        ? vueDiapositive.ActualWidth / 960 * 100
        : sliderZoom.Value;

    private void ChangerZoom(double pourcent)
    {
        double valeur = Math.Clamp(Math.Round(pourcent / 5) * 5, sliderZoom.Minimum, sliderZoom.Maximum);
        if (Math.Abs(sliderZoom.Value - valeur) < 0.1)
            SliderZoom_ValueChanged(sliderZoom, new RoutedPropertyChangedEventArgs<double>(valeur, valeur));
        else
            sliderZoom.Value = valeur;
    }

    private void ZoomPlus_Click(object sender, RoutedEventArgs e) => ChangerZoom(ZoomActuel + PasZoom);

    private void ZoomMoins_Click(object sender, RoutedEventArgs e) => ChangerZoom(ZoomActuel - PasZoom);

    // Ctrl + molette sur la diapositive = zoom (sans Ctrl, la molette fait défiler)
    private void ZoneDiapositive_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
    {
        if (!Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
            return;

        ChangerZoom(ZoomActuel + (e.Delta > 0 ? PasZoom : -PasZoom));
        e.Handled = true;
    }

    // ---------- Trieuse de diapositives ----------

    private void Trieuse_Change(object sender, RoutedEventArgs e)
    {
        bool trieuseVisible = btnTrieuse.IsChecked == true;

        if (trieuseVisible)
            trieuse.Rafraichir();   // miniatures à jour

        trieuse.Visibility = trieuseVisible ? Visibility.Visible : Visibility.Collapsed;
        zoneEdition.Visibility = trieuseVisible ? Visibility.Collapsed : Visibility.Visible;

        // Les boutons des panneaux et du zoom ne concernent que la zone d'édition
        btnMiniatures.IsEnabled = !trieuseVisible;
        btnProprietes.IsEnabled = !trieuseVisible;
    }
}
