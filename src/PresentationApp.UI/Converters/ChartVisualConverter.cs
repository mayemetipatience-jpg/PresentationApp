using System.Globalization;
using System.Windows.Data;
using PresentationApp.Core.Models;
using PresentationApp.UI.Canvas;

namespace PresentationApp.UI.Converters;

// Dessine un graphique pour les miniatures, avec le même dessin que le canevas
// (ChartVisualBuilder) : la miniature ressemble au vrai graphique.
public class ChartVisualConverter : IValueConverter
{
    public object? Convert(object value, Type targetType, object? parameter, CultureInfo culture)
        => value is ChartElement graphique ? ChartVisualBuilder.Creer(graphique) : null;

    public object ConvertBack(object value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
