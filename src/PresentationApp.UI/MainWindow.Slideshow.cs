using System.Windows;
using PresentationApp.Core.Models;
using PresentationApp.UI.Views;

namespace PresentationApp.UI;

// Lancement du diaporama en plein écran (fenêtre PresentationWindow de l'Étudiant 5).
// Les transitions et animations réglées dans le ruban sont jouées automatiquement,
// et les touches P / L / T / R ouvrent le mode présentateur et le pointeur laser.
public partial class MainWindow
{
    private void DemarrerDiaporama(bool depuisSelection)
    {
        List<Slide> diapositives = _vm.Slides.ToList();

        if (diapositives.Count == 0)
        {
            Informer("La présentation ne contient aucune diapositive.", "Diaporama");
            return;
        }

        int depart = depuisSelection && _vm.SelectedSlide != null
            ? Math.Max(0, diapositives.IndexOf(_vm.SelectedSlide))
            : 0;

        var fenetre = new PresentationWindow(diapositives, depart) { Owner = this };
        fenetre.ShowDialog();
    }
}
