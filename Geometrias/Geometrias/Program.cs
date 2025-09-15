using System;
using System.Collections.Generic;
using Geometry;

class Program
{
    static void Main()
    {
        var circle = new Circle(nameof(Circle), 5);
        var square = new Square(nameof(Square), 10);
        var rhombus = new Rhombus(nameof(Rhombus), 5, 10, 7);
        var kite = new Kite(nameof(Kite), 5, 10, 6, 5);
        var rectangle = new Rectangle(nameof(Rectangle), 67.78604545, 4.57195455);
        var parallelogram = new Parallelogram(nameof(Parallelogram), 55.00, 14.32, 88.1515573);
        var triangle = new Triangle(nameof(Triangle), 45.56, 12.34, 27.09, 15.0);
        var trapeze = new Trapeze(nameof(Trapeze), 20, 30, 25, 25, 290.9090909);
        var figures = new List<GeometricFigure>
        {
            circle, square, rhombus, kite, rectangle, parallelogram, triangle, trapeze
        };

        foreach (var figure in figures)
        {
            Console.WriteLine($"{figure.Name,-15} => Area: {figure.GetArea(),12:F5}   Perimeter: {figure.GetPerimeter(),12:F5}");
        }
    }
}

