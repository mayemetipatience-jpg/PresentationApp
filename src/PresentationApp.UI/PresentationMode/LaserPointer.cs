using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using CanvasControl = System.Windows.Controls.Canvas;

namespace PresentationApp.UI.PresentationMode;

// Pointeur laser du mode présentateur (Étudiant 5).
// Un point rouge lumineux suit la souris sur un calque transparent,
// au-dessus de la diapositive. La touche L l'active ou le désactive.
public sealed class LaserPointer
{
    private const double Taille = 18;

    private readonly CanvasControl _calque;
    private readonly Ellipse _point;

    public LaserPointer(CanvasControl calque)
    {
        _calque = calque ?? throw new ArgumentNullException(nameof(calque));

        var lueur = new RadialGradientBrush
        {
            Center = new Point(.5, .5),
            GradientOrigin = new Point(.5, .5)
        };
        lueur.GradientStops.Add(new GradientStop(Color.FromRgb(255, 120, 120), 0));
        lueur.GradientStops.Add(new GradientStop(Color.FromArgb(200, 229, 46, 40), .45));
        lueur.GradientStops.Add(new GradientStop(Color.FromArgb(0, 229, 46, 40), 1));

        _point = new Ellipse
        {
            Width = Taille,
            Height = Taille,
            Fill = lueur,
            IsHitTestVisible = false,
            Visibility = Visibility.Collapsed,
            Effect = new DropShadowEffect
            {
                Color = Color.FromRgb(229, 46, 40),
                BlurRadius = 18,
                ShadowDepth = 0,
                Opacity = .9
            }
        };

        _calque.Children.Add(_point);
    }

    public bool Actif { get; private set; }

    public void Activer()
    {
        Actif = true;
        _point.Visibility = Visibility.Visible;
    }

    public void Desactiver()
    {
        Actif = false;
        _point.Visibility = Visibility.Collapsed;
    }

    public void Basculer()
    {
        if (Actif)
            Desactiver();
        else
            Activer();
    }

    // Place le point sous le curseur, sur le calque du diaporama.
    public void Deplacer(Point position)
    {
        CanvasControl.SetLeft(_point, position.X - Taille / 2);
        CanvasControl.SetTop(_point, position.Y - Taille / 2);
    }
}
