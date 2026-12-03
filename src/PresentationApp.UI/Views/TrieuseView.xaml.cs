using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace PresentationApp.UI.Views;

// Trieuse de diapositives. Le glisser-déposer est partagé avec le panneau des miniatures.
public partial class TrieuseView : UserControl
{
    private readonly GlisserDeposerDiapositives _glisserDeposer;

    // Double-clic sur une diapositive : la fenêtre revient à l'affichage normal
    public event Action? ModificationDemandee;

    public TrieuseView()
    {
        InitializeComponent();
        _glisserDeposer = new GlisserDeposerDiapositives(lstTrieuse);
    }

    public void Rafraichir() => lstTrieuse.Items.Refresh();

    private void Liste_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (GlisserDeposerDiapositives.TrouverDiapositive(e.OriginalSource as DependencyObject) != null)
            ModificationDemandee?.Invoke();
    }
}
