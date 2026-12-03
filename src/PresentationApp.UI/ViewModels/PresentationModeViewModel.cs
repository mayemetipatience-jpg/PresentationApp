using System.Diagnostics;
using System.Windows.Threading;
using PresentationApp.Core.Models;

namespace PresentationApp.UI.ViewModels;

// ViewModel du mode présentation (Étudiant 5).
// Il garde l'état du diaporama : diapositive courante, minuterie du mode
// présentateur et pointeur laser. La fenêtre PresentationWindow ne fait
// qu'afficher cet état et lui transmettre les touches du clavier.
public class PresentationModeViewModel : ObservableObject
{
    private readonly IReadOnlyList<Slide> _diapositives;
    private readonly Stopwatch _chronometre = new();
    private readonly DispatcherTimer _horloge;
    private int _index;
    private bool _modePresentateur;
    private bool _pointeurLaser;
    private bool _minuterieEnPause;

    public PresentationModeViewModel(IReadOnlyList<Slide> diapositives, int indexDepart = 0)
    {
        ArgumentNullException.ThrowIfNull(diapositives);
        if (diapositives.Count == 0)
            throw new ArgumentException("La présentation ne contient aucune diapositive.", nameof(diapositives));

        _diapositives = diapositives;
        _index = Math.Clamp(indexDepart, 0, diapositives.Count - 1);

        _horloge = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _horloge.Tick += (_, _) => OnPropertyChanged(nameof(TempsEcoule));

        _chronometre.Start();
        _horloge.Start();
    }

    // ---------- Diapositive courante ----------

    public int NombreDiapositives => _diapositives.Count;

    public int Index => _index;

    public Slide DiapositiveCourante => _diapositives[_index];

    // La diapositive suivante est montrée dans le mode présentateur.
    public Slide? DiapositiveSuivante
        => _index + 1 < _diapositives.Count ? _diapositives[_index + 1] : null;

    public bool ADiapositiveSuivante => DiapositiveSuivante != null;

    public string NumeroDiapositive => $"Diapositive {_index + 1} / {NombreDiapositives}";

    // ---------- Minuterie du mode présentateur ----------

    public string TempsEcoule
    {
        get
        {
            TimeSpan temps = _chronometre.Elapsed;
            return temps.TotalHours >= 1 ? temps.ToString(@"h\:mm\:ss") : temps.ToString(@"mm\:ss");
        }
    }

    public bool MinuterieEnPause => _minuterieEnPause;

    public string EtatMinuterie => _minuterieEnPause ? "Minuterie en pause" : "Minuterie en cours";

    // ---------- Options du mode présentateur ----------

    public bool ModePresentateur
    {
        get => _modePresentateur;
        set => SetProperty(ref _modePresentateur, value);
    }

    public bool PointeurLaser
    {
        get => _pointeurLaser;
        set => SetProperty(ref _pointeurLaser, value);
    }

    // ---------- Navigation ----------

    // Avance (delta > 0) ou recule d'une diapositive.
    // Renvoie false quand on est déjà au début ou à la fin.
    public bool Naviguer(int delta)
    {
        int cible = _index + delta;
        if (cible < 0 || cible >= NombreDiapositives)
            return false;

        _index = cible;
        NotifierDiapositive();
        return true;
    }

    public bool AllerAuDebut() => AllerA(0);

    public bool AllerALaFin() => AllerA(NombreDiapositives - 1);

    private bool AllerA(int index)
    {
        if (index < 0 || index >= NombreDiapositives || index == _index)
            return false;

        _index = index;
        NotifierDiapositive();
        return true;
    }

    private void NotifierDiapositive()
    {
        OnPropertyChanged(nameof(Index));
        OnPropertyChanged(nameof(DiapositiveCourante));
        OnPropertyChanged(nameof(DiapositiveSuivante));
        OnPropertyChanged(nameof(ADiapositiveSuivante));
        OnPropertyChanged(nameof(NumeroDiapositive));
    }

    // ---------- Commandes des touches ----------

    // P : bascule entre le diaporama simple et le mode présentateur
    public void BasculerModePresentateur() => ModePresentateur = !ModePresentateur;

    // L : affiche ou cache le pointeur laser
    public void BasculerPointeurLaser() => PointeurLaser = !PointeurLaser;

    // T : met la minuterie en pause ou la reprend
    public void BasculerMinuterie()
    {
        _minuterieEnPause = !_minuterieEnPause;

        if (_minuterieEnPause)
        {
            _chronometre.Stop();
            _horloge.Stop();
        }
        else
        {
            _chronometre.Start();
            _horloge.Start();
        }

        OnPropertyChanged(nameof(MinuterieEnPause));
        OnPropertyChanged(nameof(EtatMinuterie));
        OnPropertyChanged(nameof(TempsEcoule));
    }

    // R : remet la minuterie à zéro, sans changer pause ou marche
    public void ReinitialiserMinuterie()
    {
        if (_minuterieEnPause)
            _chronometre.Reset();
        else
            _chronometre.Restart();

        OnPropertyChanged(nameof(TempsEcoule));
    }

    // Appelé à la fermeture du diaporama : plus aucune horloge ne tourne.
    public void Arreter()
    {
        _horloge.Stop();
        _chronometre.Stop();
    }
}
