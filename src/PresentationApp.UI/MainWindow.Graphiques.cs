using System.Windows;
using System.Windows.Input;
using PresentationApp.Core.Commands;
using PresentationApp.Core.Models;
using PresentationApp.UI.Services;

namespace PresentationApp.UI;

// Graphiques (onglet « Insertion ») : insertion, puis modification au double-clic
// dans la fenêtre ChartEditorWindow. Les deux passent par l'historique (Ctrl+Z).
public partial class MainWindow
{
    private void InsererGraphique()
    {
        AjouterElement(new ChartElement
        {
            X = 250, Y = 120, Width = 460, Height = 300,
            ChartType = ChartType.Column,
            Title = "Mon graphique",
            HorizontalAxisTitle = "Catégories",
            VerticalAxisTitle = "Valeurs"
        });
    }

    // Le canevas marque ses clics comme traités : on s'abonne aussi aux clics déjà traités
    private void BrancherDoubleClicGraphique()
    {
        slideCanvas.AddHandler(MouseLeftButtonDownEvent,
            new MouseButtonEventHandler(SlideCanvas_DoubleClic), handledEventsToo: true);
    }

    private void SlideCanvas_DoubleClic(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount == 2 && slideCanvas.ElementSelectionne is ChartElement graphique)
        {
            ModifierGraphique(graphique);
            e.Handled = true;
        }
    }

    private void ModifierGraphique(ChartElement graphique)
    {
        if (graphique.IsLocked)
        {
            InformerVerrouille();
            return;
        }

        EtatGraphique avant = EtatGraphique.Photographier(graphique);

        var fenetre = new ChartEditorWindow(graphique) { Owner = this };
        if (fenetre.ShowDialog() != true)
            return;

        // La fenêtre a déjà modifié le graphique : « faire » remet simplement l'état obtenu
        EtatGraphique apres = EtatGraphique.Photographier(graphique);
        _vm.History.Execute(new ActionAnnulable("Modifier le graphique",
            faire: () => apres.Restaurer(graphique),
            defaire: () => avant.Restaurer(graphique)));
    }

    // Copie des données d'un graphique, pour Annuler / Refaire et pour le copier-coller
    private sealed record EtatGraphique(
        ChartType Type, string Titre, string Legende, string AxeHorizontal, string AxeVertical,
        List<string> Categories, List<double> Valeurs, List<string> Couleurs,
        bool AfficherLegende, bool AfficherValeurs, bool AfficherQuadrillage)
    {
        public static EtatGraphique Photographier(ChartElement g) => new(
            g.ChartType, g.Title, g.LegendTitle, g.HorizontalAxisTitle, g.VerticalAxisTitle,
            g.Categories.ToList(), g.Values.ToList(), g.Colors.ToList(),
            g.ShowLegend, g.ShowValues, g.ShowGridLines);

        public void Restaurer(ChartElement g)
        {
            g.ChartType = Type;
            g.Title = Titre;
            g.LegendTitle = Legende;
            g.HorizontalAxisTitle = AxeHorizontal;
            g.VerticalAxisTitle = AxeVertical;
            g.Categories = Categories.ToList();
            g.Values = Valeurs.ToList();
            g.Colors = Couleurs.ToList();
            g.ShowLegend = AfficherLegende;
            g.ShowValues = AfficherValeurs;
            g.ShowGridLines = AfficherQuadrillage;
        }
    }

    private static ChartElement ClonerGraphique(ChartElement graphique)
    {
        var copie = new ChartElement();
        EtatGraphique.Photographier(graphique).Restaurer(copie);
        return copie;
    }
}
