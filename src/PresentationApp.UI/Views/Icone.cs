using System.Windows;

namespace PresentationApp.UI.Views;

// Icône d'un bouton du ruban : un caractère de la police « Segoe MDL2 Assets »
// (présente sur Windows 10 et 11). Exemple en XAML :
//     <Button views:Icone.Glyphe="&#xE77F;" Content="Coller" Style="{StaticResource BoutonRubanGrand}"/>
// Le Tag du bouton reste libre pour le nom de l'action (voir ToolbarView).
public static class Icone
{
    public static readonly DependencyProperty GlypheProperty =
        DependencyProperty.RegisterAttached("Glyphe", typeof(string), typeof(Icone),
            new FrameworkPropertyMetadata(string.Empty));

    public static string GetGlyphe(DependencyObject element) => (string)element.GetValue(GlypheProperty);

    public static void SetGlyphe(DependencyObject element, string valeur) => element.SetValue(GlypheProperty, valeur);
}
