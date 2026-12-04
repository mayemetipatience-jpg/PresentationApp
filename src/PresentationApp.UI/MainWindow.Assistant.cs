using PresentationApp.Core.Commands;
using PresentationApp.Core.Models;
using PresentationApp.UI.Views;

namespace PresentationApp.UI;

// Assistant de structure (Étudiant 5) : un plan en texte devient des diapositives.
// Chaque diapositive est ajoutée avec AddSlideCommand, donc Ctrl+Z les retire.
public partial class MainWindow
{
    private void OuvrirAssistantStructure()
    {
        var fenetre = new AssistantStructureWindow { Owner = this };
        if (fenetre.ShowDialog() != true || fenetre.Diapositives.Count == 0)
            return;

        int position = _vm.SelectedSlide != null
            ? _vm.Slides.IndexOf(_vm.SelectedSlide) + 1
            : _vm.Slides.Count;

        foreach (Slide diapositive in fenetre.Diapositives)
        {
            _vm.History.Execute(new AddSlideCommand(_vm.CurrentPresentation, diapositive, position));
            position++;
        }

        _vm.SelectedSlide = fenetre.Diapositives[0];
        MarquerModifie();

        Informer(
            $"{fenetre.Diapositives.Count} diapositive(s) ajoutée(s) depuis le plan.",
            "Assistant de structure");
    }
}
