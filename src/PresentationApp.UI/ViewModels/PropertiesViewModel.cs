using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using PresentationApp.Core.Commands;
using PresentationApp.Core.Models;
using PresentationApp.UI.Services;

namespace PresentationApp.UI.ViewModels;

// Une couleur proposée dans les listes (nom affiché + code hexadécimal)
public record CouleurChoix(string Nom, string Hex);

// Une ligne de la liste des calques
public record CalqueItem(SlideElement Element, string Nom);

// ViewModel du panneau de propriétés (à droite) et de la mise en forme du ruban.
// Il affiche les valeurs de l'élément sélectionné. Quand l'utilisateur les change,
// il passe par ElementService : chaque modification peut donc être annulée (Ctrl+Z).
public class PropertiesViewModel : ObservableObject
{
    private const double TailleMinimum = 10;
    private readonly MainViewModel _main;

    public PropertiesViewModel(MainViewModel main)
    {
        _main = main;

        AlignerGaucheCommand = new RelayCommand(() => TextAlignment = "Left", () => EstTexte);
        AlignerCentreCommand = new RelayCommand(() => TextAlignment = "Center", () => EstTexte);
        AlignerDroiteCommand = new RelayCommand(() => TextAlignment = "Right", () => EstTexte);
        PivoterCommand = new RelayCommand(() => Rotation = Rotation + 90, () => Modifiable);
        VerrouillerCommand = new RelayCommand(BasculerVerrouillage, () => AElement);
        ModifierGraphiqueCommand = new RelayCommand(() => ModifierGraphiqueDemande?.Invoke(), () => EstGraphique);

        _main.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(MainViewModel.SelectedSlide))
                RechargerCalques();
            if (e.PropertyName is nameof(MainViewModel.SelectedElement) or nameof(MainViewModel.SelectedSlide))
                Recharger();
        };

        // Après chaque action ou Annuler/Refaire, les valeurs ont pu changer
        _main.History.Changed += (_, _) =>
        {
            RechargerCalques();
            Recharger();
        };

        RechargerCalques();
    }

    // Accès aux commandes générales (Annuler, Refaire, Supprimer) pour le ruban
    public MainViewModel Main => _main;

    private SlideElement? Element => _main.SelectedElement;

    // ---------- Ce qui est sélectionné ----------

    public bool AElement => Element != null;
    public bool AucunElement => Element == null;

    // Un élément verrouillé reste visible mais ne peut plus être modifié
    public bool EstVerrouille => Element?.IsLocked == true;
    public bool Modifiable => Element is { IsLocked: false };
    public bool EstTexte => Element is TextElement && Modifiable;
    public bool EstForme => Element is ShapeElement && Modifiable;
    public bool EstGraphique => Element is ChartElement && Modifiable;
    public string TexteVerrouillage => EstVerrouille ? "Déverrouiller" : "Verrouiller";

    // Icône du bouton (police Segoe MDL2 Assets) : cadenas ouvert ou fermé
    public string IconeVerrouillage => EstVerrouille ? "\uE785" : "\uE72E";

    public string Titre => Element switch
    {
        null => "Aucun élément sélectionné",
        TextElement => "Zone de texte",
        ShapeElement forme => "Forme : " + CatalogueFormes.Nom(forme.ShapeType),
        ImageElement => "Image",
        TableElement tableau => $"Tableau : {tableau.Rows} x {tableau.Columns}",
        ChartElement graphique => "Graphique : " + graphique.Title,
        _ => "Élément"
    } + (EstVerrouille ? "  (verrouillé)" : string.Empty);

    // Prévient la fenêtre pour que le canevas bloque (ou débloque) l'élément
    public event Action? VerrouillageModifie;

    // La fenêtre ouvre l'éditeur de graphique (ChartEditorWindow)
    public event Action? ModifierGraphiqueDemande;

    // ---------- Diapositive affichée (quand aucun élément n'est sélectionné) ----------

    public string TitreDiapositive
    {
        get
        {
            if (_main.SelectedSlide is not { } diapositive)
                return "Aucune diapositive";
            int numero = _main.Slides.IndexOf(diapositive) + 1;
            return $"Diapositive {numero} sur {_main.SlideCount}";
        }
    }

    public string ResumeDiapositive
    {
        get
        {
            if (_main.SelectedSlide is not { } diapositive)
                return string.Empty;
            int nombre = diapositive.Elements.Count;
            string elements = nombre switch { 0 => "Aucun élément", 1 => "1 élément", _ => $"{nombre} éléments" };
            string transition = diapositive.Transition.Type == TransitionType.None
                ? "pas de transition"
                : "transition « " + EffetsViewModel.NomTransition(diapositive.Transition.Type) + " »";
            return $"{elements} · {transition}";
        }
    }

    // Couleur de fond de la diapositive affichée (annulable avec Ctrl+Z)
    public string CouleurFondDiapositive
    {
        get => Majuscules(_main.SelectedSlide?.BackgroundColor);
        set
        {
            if (_main.SelectedSlide is not { } diapositive || string.IsNullOrWhiteSpace(value) ||
                string.Equals(diapositive.BackgroundColor, value, StringComparison.OrdinalIgnoreCase))
                return;

            string ancienne = diapositive.BackgroundColor;
            _main.History.Execute(new ActionAnnulable("Couleur de fond",
                faire: () => diapositive.BackgroundColor = value,
                defaire: () => diapositive.BackgroundColor = ancienne));
        }
    }

    // Couleurs proposées pour le fond (ruban « Création » et panneau de propriétés)
    public static IReadOnlyList<CouleurChoix> CouleursDeFond { get; } = new CouleurChoix[]
    {
        new("Blanc", "#FFFFFF"), new("Gris très clair", "#F2F2F2"), new("Ivoire", "#FAF9F6"),
        new("Bleu pâle", "#DDEBF7"), new("Vert pâle", "#E2F0D9"), new("Jaune pâle", "#FFF2CC"),
        new("Orange pâle", "#FCE4D6"), new("Violet pâle", "#E4DFEC"), new("Bleu nuit", "#1F3864"),
        new("Violet foncé", "#3A1F63"), new("Vert forêt", "#245C38"), new("Anthracite", "#202124")
    };

    public IReadOnlyList<CouleurChoix> CouleursFond => CouleursDeFond;

    // ---------- Listes proposées à l'utilisateur ----------

    public IReadOnlyList<string> Polices { get; } = new[]
    {
        "Segoe UI", "Arial", "Calibri", "Times New Roman", "Verdana", "Georgia", "Comic Sans MS"
    };

    public IReadOnlyList<double> Tailles { get; } = new double[]
    {
        8, 10, 12, 14, 16, 18, 20, 24, 28, 32, 36, 48, 60, 72
    };

    public IReadOnlyList<double> Epaisseurs { get; } = new double[] { 0, 1, 2, 3, 4, 6, 8 };

    public IReadOnlyList<CouleurChoix> Couleurs { get; } = new CouleurChoix[]
    {
        new("Noir", "#000000"), new("Blanc", "#FFFFFF"), new("Gris", "#808080"),
        new("Gris clair", "#D9D9D9"), new("Rouge", "#FF0000"), new("Orange", "#FFA500"),
        new("Jaune", "#FFD700"), new("Vert", "#008000"), new("Bleu clair", "#ADD8E6"),
        new("Bleu", "#0000FF"), new("Bleu nuit", "#1F3864"), new("Violet", "#800080"),
        new("Rose", "#FF69B4"), new("Marron", "#8B4513"), new("Transparent", "#00FFFFFF")
    };

    // ---------- Position, taille, rotation ----------

    public double X
    {
        get => Element?.X ?? 0;
        set
        {
            if (ElementModifiable is { } el && Different(el.X, value))
                _main.ElementOperations.Move(el, Math.Max(0, value), el.Y);
            Resynchroniser();
        }
    }

    public double Y
    {
        get => Element?.Y ?? 0;
        set
        {
            if (ElementModifiable is { } el && Different(el.Y, value))
                _main.ElementOperations.Move(el, el.X, Math.Max(0, value));
            Resynchroniser();
        }
    }

    public double Width
    {
        get => Element?.Width ?? 0;
        set
        {
            if (ElementModifiable is { } el && Different(el.Width, value))
                _main.ElementOperations.Resize(el, el.X, el.Y, Math.Max(TailleMinimum, value), el.Height);
            Resynchroniser();
        }
    }

    public double Height
    {
        get => Element?.Height ?? 0;
        set
        {
            if (ElementModifiable is { } el && Different(el.Height, value))
                _main.ElementOperations.Resize(el, el.X, el.Y, el.Width, Math.Max(TailleMinimum, value));
            Resynchroniser();
        }
    }

    // Toujours ramenée entre 0 et 360 degrés
    public double Rotation
    {
        get => Element?.Rotation ?? 0;
        set
        {
            double angle = ((value % 360) + 360) % 360;
            if (ElementModifiable is { } el && Different(el.Rotation, angle))
                _main.ElementOperations.Rotate(el, angle);
            Resynchroniser();
        }
    }

    // ---------- Texte ----------

    public string FontFamily
    {
        get => Element?.Style.FontFamily ?? string.Empty;
        set
        {
            if (!string.IsNullOrWhiteSpace(value) && Element?.Style.FontFamily != value)
                ModifierStyle(s => s.FontFamily = value);
        }
    }

    public double FontSize
    {
        get => Element?.Style.FontSize ?? 0;
        set
        {
            // Contrôle de saisie : une taille de police raisonnable
            if (value >= 1 && value <= 400 && Element is { } el && Different(el.Style.FontSize, value))
                ModifierStyle(s => s.FontSize = value);
            Resynchroniser();
        }
    }

    public bool IsBold
    {
        get => Element?.Style.IsBold ?? false;
        set => ModifierStyle(s => s.IsBold = value);
    }

    public bool IsItalic
    {
        get => Element?.Style.IsItalic ?? false;
        set => ModifierStyle(s => s.IsItalic = value);
    }

    public bool IsUnderline
    {
        get => Element?.Style.IsUnderline ?? false;
        set => ModifierStyle(s => s.IsUnderline = value);
    }

    public string TextAlignment
    {
        get => Element?.Style.TextAlignment ?? "Left";
        set
        {
            if (Element?.Style.TextAlignment != value)
                ModifierStyle(s => s.TextAlignment = value);
        }
    }

    // ---------- Couleurs et contour ----------
    // Les codes sont mis en majuscules pour correspondre à la liste Couleurs

    public string TextColor
    {
        get => Majuscules(Element?.Style.TextColor);
        set => ChangerCouleur(value, TextColor, s => s.TextColor = value);
    }

    public string FillColor
    {
        get => Majuscules(Element?.Style.FillColor);
        set => ChangerCouleur(value, FillColor, s => s.FillColor = value);
    }

    public string StrokeColor
    {
        get => Majuscules(Element?.Style.StrokeColor);
        set => ChangerCouleur(value, StrokeColor, s => s.StrokeColor = value);
    }

    public double StrokeThickness
    {
        get => Element?.Style.StrokeThickness ?? 0;
        set
        {
            if (value >= 0 && Element is { } el && Different(el.Style.StrokeThickness, value))
                ModifierStyle(s => s.StrokeThickness = value);
        }
    }

    // ---------- Commandes du ruban ----------

    public RelayCommand AlignerGaucheCommand { get; }
    public RelayCommand AlignerCentreCommand { get; }
    public RelayCommand AlignerDroiteCommand { get; }
    public RelayCommand PivoterCommand { get; }
    public RelayCommand VerrouillerCommand { get; }
    public RelayCommand ModifierGraphiqueCommand { get; }

    private void BasculerVerrouillage()
    {
        if (Element is not { } el)
            return;

        el.IsLocked = !el.IsLocked;
        VerrouillageModifie?.Invoke();
        RechargerCalques();
        Recharger();
    }

    // ---------- Liste des calques (du premier plan vers l'arrière-plan) ----------

    public ObservableCollection<CalqueItem> Calques { get; } = new();

    public CalqueItem? CalqueSelectionne
    {
        get => Calques.FirstOrDefault(c => ReferenceEquals(c.Element, Element));
        set
        {
            if (value != null && !ReferenceEquals(value.Element, Element))
                _main.SelectedElement = value.Element;
        }
    }

    public void RechargerCalques()
    {
        Calques.Clear();

        if (_main.SelectedSlide is { } diapositive)
        {
            foreach (SlideElement element in diapositive.Elements.OrderByDescending(e => e.ZIndex))
                Calques.Add(new CalqueItem(element, NommerCalque(element)));
        }

        OnPropertyChanged(nameof(CalqueSelectionne));
    }

    // Relit toutes les valeurs de l'élément (après une sélection ou une modification)
    public void Recharger()
    {
        OnPropertyChanged(string.Empty);   // chaîne vide = « toutes les propriétés ont changé »
        AlignerGaucheCommand.RaiseCanExecuteChanged();
        AlignerCentreCommand.RaiseCanExecuteChanged();
        AlignerDroiteCommand.RaiseCanExecuteChanged();
        PivoterCommand.RaiseCanExecuteChanged();
        VerrouillerCommand.RaiseCanExecuteChanged();
        ModifierGraphiqueCommand.RaiseCanExecuteChanged();
    }

    private SlideElement? ElementModifiable => Modifiable ? Element : null;

    // ---------- Outils internes ----------

    // Copie le style, applique la modification, puis l'envoie à l'historique Undo/Redo
    private void ModifierStyle(Action<ElementStyle> modification)
    {
        if (ElementModifiable is not { } el)
            return;

        ElementStyle nouveau = ChangeStyleCommand.Copy(el.Style);
        modification(nouveau);
        _main.ElementOperations.ChangeStyle(el, nouveau);
    }

    private void ChangerCouleur(string? nouvelle, string actuelle, Action<ElementStyle> modification)
    {
        if (!string.IsNullOrWhiteSpace(nouvelle) &&
            !string.Equals(nouvelle, actuelle, StringComparison.OrdinalIgnoreCase))
            ModifierStyle(modification);
    }

    // Si la valeur saisie a été refusée ou corrigée (ex : largeur négative),
    // on réaffiche la vraie valeur dans le champ.
    private void Resynchroniser([CallerMemberName] string? propriete = null)
        => OnPropertyChanged(propriete);

    private static bool Different(double a, double b) => Math.Abs(a - b) > 0.001;

    private static string Majuscules(string? couleur) => couleur?.ToUpperInvariant() ?? string.Empty;

    private static string NommerCalque(SlideElement element)
    {
        string nom;
        switch (element)
        {
            case TextElement texte:
                string contenu = string.IsNullOrWhiteSpace(texte.Text)
                    ? "Texte vide"
                    : texte.Text.Replace("\r", " ").Replace("\n", " ").Trim();
                nom = "Texte : " + (contenu.Length > 25 ? contenu[..25] + "..." : contenu);
                break;
            case ShapeElement forme:
                nom = "Forme : " + CatalogueFormes.Nom(forme.ShapeType);
                break;
            case ImageElement:
                nom = "Image";
                break;
            case TableElement tableau:
                nom = $"Tableau : {tableau.Rows} x {tableau.Columns}";
                break;
            case ChartElement graphique:
                nom = "Graphique : " + graphique.Title;
                break;
            default:
                nom = "Élément";
                break;
        }
        return element.IsLocked ? "🔒 " + nom : nom;
    }
}
