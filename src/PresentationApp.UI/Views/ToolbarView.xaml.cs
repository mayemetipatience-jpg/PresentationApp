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
        paletteFonds.ItemsSource = CouleursDeFond;
    }

    // Couleurs proposées pour le fond des diapositives
    public static IReadOnlyList<CouleurChoix> CouleursDeFond { get; } = new CouleurChoix[]
    {
        new("Blanc", "#FFFFFF"), new("Gris très clair", "#F2F2F2"), new("Ivoire", "#FAF9F6"),
        new("Bleu pâle", "#DDEBF7"), new("Vert pâle", "#E2F0D9"), new("Jaune pâle", "#FFF2CC"),
        new("Orange pâle", "#FCE4D6"), new("Violet pâle", "#E4DFEC"), new("Bleu nuit", "#1F3864"),
        new("Violet foncé", "#3A1F63"), new("Vert forêt", "#245C38"), new("Anthracite", "#202124")
    };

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
