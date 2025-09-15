using System;


namespace Geometry
{
    public class Circle : GeometricFigure
    {
        public double R { get; set; }

        public Circle(string name, double r) : base(name)
        {
            R = r;
        }

        public override double GetArea() => Math.PI * R * R;   
        public override double GetPerimeter() => 2 * Math.PI * R; 

        private void Validate()
        {
            if (R <= 0) throw new ArgumentException("El radio debe ser positivo.");
        }
    }
}
