using PresentationApp.Core.Models;

namespace PresentationApp.Core.Services;

// Une diapositive lue dans un plan : son titre et ses points.
public sealed record DiapositivePlan(string? Titre, IReadOnlyList<string> Points);

// Assistant de structure (Étudiant 5) : un plan en texte devient des diapositives.
// Convention du plan :
//   - une ligne ordinaire est le titre d'une nouvelle diapositive ;
//   - une ligne qui commence par -, *, •, – ou ### est un point de la
//     diapositive courante ;
//   - les lignes vides sont ignorées.
// Le service ne dépend pas de WPF : il est testé dans PresentationApp.Tests.
public static class StructureAssistant
{
    // Positions en pixels, sur une diapositive de 960 x 540.
    private const double Marge = 60;
    private const double LargeurUtile = 840;
    private const double HauteurDiapositive = 540;

    // Lit le plan et renvoie les diapositives à créer, dans l'ordre.
    public static IReadOnlyList<DiapositivePlan> Analyser(string? plan)
    {
        var diapositives = new List<DiapositivePlan>();
        if (string.IsNullOrWhiteSpace(plan))
            return diapositives;

        string? titre = null;
        var points = new List<string>();

        foreach (string ligneBrute in plan.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n'))
        {
            string ligne = ligneBrute.Trim();
            if (ligne.Length == 0)
                continue;

            if (EstUnPoint(ligne))
            {
                string point = NettoyerPoint(ligne);
                if (point.Length > 0)
                    points.Add(point);
                continue;
            }

            // Une nouvelle ligne de titre commence une nouvelle diapositive.
            if (titre != null || points.Count > 0)
                diapositives.Add(new DiapositivePlan(titre, points.ToArray()));

            titre = NettoyerTitre(ligne);
            points = new List<string>();
        }

        if (titre != null || points.Count > 0)
            diapositives.Add(new DiapositivePlan(titre, points.ToArray()));

        return diapositives;
    }

    // Crée les diapositives du plan, prêtes à être ajoutées à la présentation.
    public static List<Slide> CreerDiapositives(string? plan)
    {
        var diapositives = new List<Slide>();

        foreach (DiapositivePlan definition in Analyser(plan))
            diapositives.Add(CreerDiapositive(definition));

        return diapositives;
    }

    public static Slide CreerDiapositive(DiapositivePlan definition)
    {
        var diapositive = new Slide();
        double y = 70;

        if (!string.IsNullOrWhiteSpace(definition.Titre))
        {
            diapositive.Elements.Add(new TextElement
            {
                Text = definition.Titre!,
                X = Marge,
                Y = y,
                Width = LargeurUtile,
                Height = 100,
                Style = new ElementStyle
                {
                    FontSize = 32,
                    IsBold = true,
                    TextColor = "#1F1235"
                }
            });
            y = 190;
        }

        if (definition.Points.Count > 0)
        {
            diapositive.Elements.Add(new TextElement
            {
                Text = string.Join("\n", definition.Points.Select(point => $"• {point}")),
                X = Marge,
                Y = y,
                Width = LargeurUtile,
                Height = HauteurDiapositive - y - 50,
                Style = new ElementStyle
                {
                    FontSize = 20,
                    TextColor = "#2B2238"
                }
            });
        }

        return diapositive;
    }

    private static bool EstUnPoint(string ligne)
    {
        char premier = ligne[0];
        return premier is '-' or '*' or '•' or '–' or '—'
            || ligne.StartsWith("###", StringComparison.Ordinal);
    }

    private static string NettoyerTitre(string ligne)
        => ligne.TrimStart('#', ' ', '\t').Trim();

    private static string NettoyerPoint(string ligne)
        => ligne.TrimStart('-', '*', '•', '–', '—', '#', ' ', '\t').Trim();
}
