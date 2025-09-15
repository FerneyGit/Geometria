using System;


namespace Geometry
{
    public class Parallelogram : Rectangle
    {
        public double H { get; set; }

        public Parallelogram(string name, double a, double b, double h) : base(name, a, b)
        {
            H = h;
        }

        public override double GetArea() => B * H;
        public override double GetPerimeter() => 2 * (A + B);

        private void Validate()
        {
            if (A <= 0 || B <= 0 || H <= 0)
                throw new ArgumentException("Lados y altura deben ser positivos.");
        }
    }
}

