using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using PresentationApp.Core.Models;
using PresentationApp.UI.Themes;
using PresentationApp.UI.ViewModels;

namespace PresentationApp.UI.Views;

// Les actions du ruban qui ont besoin de la fenêtre ou du canevas
// (boîtes de dialogue, presse-papiers, insertion à la souris, diaporama...).
public enum ActionRuban
{
    Nouveau, Ouvrir, Enregistrer, EnregistrerSous, ExporterPdf, ExporterPng,
    Coller, Couper, Copier,
    NouvelleDiapositive, DupliquerDiapositive, SupprimerDiapositive,
    SupprimerElement,
    ZoneTexte, Image, Graphique,
    AssistantStructure,
    InsererTableau, AjouterLigne, SupprimerLigne, AjouterColonne, SupprimerColonne,
    PremierPlan, ArrierePlan, Avancer, Reculer, FondPartout,
    DiaporamaDebut, DiaporamaSelection
}

// Ruban. Il ne fait aucun traitement lui-même : il signale à MainWindow
// l'action demandée, et MainWindow (qui assemble les panneaux) l'exécute.
public partial class ToolbarView : UserControl
{
    private bool _majTheme;     // évite de réagir quand c'est le programme qui change le thème affiché

    public event Action<ActionRuban>? ActionDemandee;
    public event Action<ShapeType>? FormeDemandee;
    public event Action<string>? ThemeDemande;
    public event Action<string>? FondDemande;
    public event Action<string>? RecentDemande;

    public ToolbarView()
    {
        InitializeComponent();

        // Tableaux de 1 à 20 lignes / colonnes, 3 x 3 par défaut
        var nombres = Enumerable.Range(1, 20).ToList();
        cmbLignesTableau.ItemsSource = nombres;
        cmbColonnesTableau.ItemsSource = nombres;
        cmbLignesTableau.SelectedItem = 3;
        cmbColonnesTableau.SelectedItem = 3;

        galerieFormes.ItemsSource = CatalogueFormes.Toutes;

        galerieThemes.ItemsSource = PresentationTheme.GetThemes();
        paletteFonds.ItemsSource = PropertiesViewModel.CouleursDeFond;
    }

    public int LignesTableau => cmbLignesTableau.SelectedItem as int? ?? 3;
    public int ColonnesTableau => cmbColonnesTableau.SelectedItem as int? ?? 3;

    // Les onglets Transitions et Animations travaillent avec leur propre ViewModel
    public void DefinirEffets(EffetsViewModel effets)
    {
        ongletTransitions.DataContext = effets;
        ongletAnimations.DataContext = effets;
    }

    // Affiche le thème actuel sans déclencher de changement
    public void AfficherTheme(string nom)
    {
        _majTheme = true;
        galerieThemes.SelectedItem = galerieThemes.Items.OfType<PresentationTheme>().FirstOrDefault(t => t.Name == nom);
        _majTheme = false;
    }

    // ---------- Ruban replié (Ctrl+F1, double-clic sur un onglet, bouton chevron) ----------

    private bool _replie;

    public bool Replie
    {
        get => _replie;
        set
        {
            _replie = value;
            onglets.ApplyTemplate();
            if (onglets.Template.FindName("bande", onglets) is FrameworkElement bande)
                bande.Visibility = value ? Visibility.Collapsed : Visibility.Visible;

            btnReplier.Content = value ? "\uE70D" : "\uE70E";
            btnReplier.ToolTip = value ? "Afficher le ruban (Ctrl+F1)" : "Réduire le ruban (Ctrl+F1)";
            System.Windows.Automation.AutomationProperties.SetName(btnReplier,
                value ? "Afficher le ruban" : "Réduire le ruban");
        }
    }

    public void BasculerRepli() => Replie = !Replie;

    private void BtnReplier_Click(object sender, RoutedEventArgs e) => BasculerRepli();

    // Clic sur un onglet : rouvre le ruban s'il est replié. Double-clic : replie / déplie.
    private void Onglets_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (!ClicSurUnOnglet(e.OriginalSource as DependencyObject))
            return;

        if (e.ClickCount == 2)
            BasculerRepli();
        else if (_replie)
            Replie = false;
    }

    private static bool ClicSurUnOnglet(DependencyObject? element)
    {
        while (element != null && element is not TabControl)
        {
            if (element is TabItem)
                return true;
            element = element is System.Windows.Media.Visual
                ? System.Windows.Media.VisualTreeHelper.GetParent(element)
                : LogicalTreeHelper.GetParent(element);
        }
        return false;
    }

    // Affiche les dernières présentations dans l'onglet Fichier
    public void AfficherRecents(IEnumerable<string> chemins)
    {
        var recents = chemins.Select(c => new { Nom = System.IO.Path.GetFileNameWithoutExtension(c), Chemin = c }).ToList();
        listeRecents.ItemsSource = recents;
        txtAucunRecent.Visibility = recents.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void Recent_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { Tag: string chemin })
            RecentDemande?.Invoke(chemin);
    }

    // Tous les boutons d'action passent ici : leur Tag contient le nom de l'action
    private void Action_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { Tag: string nom } &&
            Enum.TryParse(nom, out ActionRuban action))
        {
            ActionDemandee?.Invoke(action);
        }
    }

    // Un clic sur une forme de la galerie l'insère au centre de la diapositive
    private void Forme_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { Tag: ShapeType type })
            FormeDemandee?.Invoke(type);
    }

    private void GalerieThemes_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_majTheme && galerieThemes.SelectedItem is PresentationTheme theme)
            ThemeDemande?.Invoke(theme.Name);
    }

    // Une pastille de couleur = nouveau fond pour la diapositive affichée
    private void Fond_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { Tag: string couleur })
            FondDemande?.Invoke(couleur);
    }

    // Entrée dans un champ numérique = valider la valeur
    private void ChampNombre_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && sender is TextBox champ)
            champ.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
    }
}
