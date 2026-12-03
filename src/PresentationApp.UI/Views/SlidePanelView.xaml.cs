using System.Windows.Controls;

namespace PresentationApp.UI.Views;

// Panneau des miniatures. Le glisser-déposer et le clic droit sont gérés par
// GlisserDeposerDiapositives (partagé avec la trieuse) ; les actions sont faites par SlideListViewModel.
public partial class SlidePanelView : UserControl
{
    private readonly GlisserDeposerDiapositives _glisserDeposer;

    public SlidePanelView()
    {
        InitializeComponent();
        _glisserDeposer = new GlisserDeposerDiapositives(lstDiapositives);
    }

    // Redessine les miniatures (après une modification faite dans le canevas)
    public void Rafraichir()
    {
        lstDiapositives.Items.Refresh();
    }
}
