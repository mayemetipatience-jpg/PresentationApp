using System.IO;
using Microsoft.Win32;
using PresentationApp.IO.Export;
using PresentationApp.UI.Export;

namespace PresentationApp.UI;

// Onglet « Fichier » : export PDF et PNG (exporteurs de l'Étudiant 4) et fichiers récents.
public partial class MainWindow
{
    private string NomPresentation => string.IsNullOrEmpty(_vm.CheminFichier)
        ? "Présentation"
        : Path.GetFileNameWithoutExtension(_vm.CheminFichier);

    private void ExporterPdf()
    {
        var dialogue = new SaveFileDialog
        {
            Title = "Exporter en PDF",
            Filter = "Document PDF (*.pdf)|*.pdf",
            DefaultExt = ".pdf",
            FileName = NomPresentation + ".pdf"
        };
        if (dialogue.ShowDialog(this) != true)
            return;

        if (Exporter(() => new PdfExporter().Export(_vm.CurrentPresentation, dialogue.FileName)))
            Informer($"PDF créé : {Path.GetFileName(dialogue.FileName)} ({_vm.SlideCount} pages).", "Exporter");
    }

    // Une image PNG par diapositive, dans un dossier choisi par l'utilisateur
    private void ExporterPng()
    {
        var dialogue = new OpenFolderDialog { Title = "Choisir le dossier des images" };
        if (dialogue.ShowDialog(this) != true)
            return;

        string dossier = Path.Combine(dialogue.FolderName, NomPresentation + " - images");
        if (Exporter(() => new PngExporter().Export(_vm.CurrentPresentation, dossier)))
            Informer($"{_vm.SlideCount} image(s) créée(s) dans « {dossier} ».", "Exporter");
    }

    // Renvoie false (et affiche l'erreur) si le fichier n'a pas pu être écrit
    private bool Exporter(Action export)
    {
        try
        {
            export();
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Erreur("L'export a échoué : " + ex.Message);
            return false;
        }
    }

    private void RetenirFichierRecent(string chemin)
    {
        _recents.Ajouter(chemin);
        ruban.AfficherRecents(_recents.Chemins);
    }
}
