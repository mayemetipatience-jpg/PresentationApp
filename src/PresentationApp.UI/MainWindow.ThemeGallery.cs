using System.Windows;
using System.Windows.Controls;

namespace PresentationApp.UI;

public partial class MainWindow
{
    private void ThemeCard_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button bouton && bouton.Tag is string nom)
            AppliquerTheme(nom);
    }
}
