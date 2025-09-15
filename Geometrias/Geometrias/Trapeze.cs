using System;

namespace Geometry
{
    public class Trapeze : Triangle
    {
        public double D { get; set; }

        public Trapeze(string name, double a, double b, double c, double d, double h) : base(name, a, b, c, h)
        {
            D = d;
        }

        public override double GetArea() => ((B + D) * H) / 2; 
        public override double GetPerimeter() => A + B + C + D;

        private void Validate()
        {
            if (A <= 0 || B <= 0 || C <= 0 || D <= 0 || H <= 0)
                throw new ArgumentException("Lados y altura deben ser positivos.");
        }
    }
}
