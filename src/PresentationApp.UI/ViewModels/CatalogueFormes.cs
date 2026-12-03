using PresentationApp.Core.Models;

namespace PresentationApp.UI.ViewModels;

// Une forme proposée dans la galerie de l'onglet Insertion
public record FormeProposee(string Nom, ShapeType Type);

// Les 20 formes, avec leur nom en français.
// Utilisé par la galerie du ruban, le panneau de propriétés et la liste des calques.
public static class CatalogueFormes
{
    public static IReadOnlyList<FormeProposee> Toutes { get; } = new FormeProposee[]
    {
        new("Rectangle", ShapeType.Rectangle), new("Rectangle arrondi", ShapeType.RoundedRectangle),
        new("Carré", ShapeType.Square), new("Ellipse", ShapeType.Ellipse),
        new("Demi-cercle", ShapeType.SemiCircle), new("Triangle", ShapeType.Triangle),
        new("Triangle inversé", ShapeType.InvertedTriangle), new("Losange", ShapeType.Diamond),
        new("Pentagone", ShapeType.Pentagon), new("Hexagone", ShapeType.Hexagon),
        new("Ligne diagonale", ShapeType.Line), new("Flèche droite", ShapeType.Arrow),
        new("Flèche gauche", ShapeType.ArrowLeft), new("Flèche vers le haut", ShapeType.ArrowUp),
        new("Flèche vers le bas", ShapeType.ArrowDown), new("Flèche double", ShapeType.DoubleArrow),
        new("Croix", ShapeType.Cross), new("Plus", ShapeType.Plus),
        new("Étoile à 5 branches", ShapeType.Star5), new("Étoile à 6 branches", ShapeType.Star6)
    };

    public static string Nom(ShapeType type)
        => Toutes.FirstOrDefault(f => f.Type == type)?.Nom ?? type.ToString();
}
