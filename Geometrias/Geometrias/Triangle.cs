using System;

namespace Geometry
{
    public class Triangle : Rectangle
    {
        public double C { get; set; }
        protected double H { get; set; } 

        public Triangle(string name, double a, double b, double c, double h) : base(name, a, b)
        {
            C = c;
            H = h;
        }

        public override double GetArea() => (B * H) / 2; 
        public override double GetPerimeter() => A + B + C;

        private void Validate()
        {
            if (A <= 0 || B <= 0 || C <= 0 || H <= 0)
                throw new ArgumentException("Lados y altura deben ser positivos.");
        }
    }
}
