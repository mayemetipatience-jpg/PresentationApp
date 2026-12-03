using System.IO;
using System.Text.Json;

namespace PresentationApp.UI.Services;

// Liste des dernières présentations ouvertes ou enregistrées (onglet Fichier).
// Elle est gardée dans %APPDATA%\MiniPowerPoint\recents.json pour la prochaine fois.
public class FichiersRecents
{
    public const int Maximum = 6;

    private readonly string _fichier;
    private readonly List<string> _chemins = new();

    public FichiersRecents(string? fichier = null)
    {
        _fichier = fichier ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "MiniPowerPoint", "recents.json");
        Charger();
    }

    // Du plus récent au plus ancien, uniquement les fichiers qui existent encore
    public IReadOnlyList<string> Chemins => _chemins.Where(File.Exists).ToList();

    public void Ajouter(string chemin)
    {
        string complet = Path.GetFullPath(chemin);
        _chemins.RemoveAll(c => string.Equals(c, complet, StringComparison.OrdinalIgnoreCase));
        _chemins.Insert(0, complet);
        if (_chemins.Count > Maximum)
            _chemins.RemoveRange(Maximum, _chemins.Count - Maximum);
        Enregistrer();
    }

    public void Retirer(string chemin)
    {
        _chemins.RemoveAll(c => string.Equals(c, chemin, StringComparison.OrdinalIgnoreCase));
        Enregistrer();
    }

    private void Charger()
    {
        try
        {
            if (File.Exists(_fichier))
                _chemins.AddRange(JsonSerializer.Deserialize<List<string>>(File.ReadAllText(_fichier)) ?? new());
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            // Liste illisible : on repart d'une liste vide, ce n'est pas grave
            _chemins.Clear();
        }
    }

    private void Enregistrer()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_fichier)!);
            File.WriteAllText(_fichier, JsonSerializer.Serialize(_chemins));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Impossible d'écrire la liste : l'application continue sans elle
        }
    }
}
