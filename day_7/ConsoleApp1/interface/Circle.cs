using ConsoleApp1.@interface;
using System;

namespace ConsoleApp1.Shapes
{
    class Circle : IShape
    {
        public double Radius { get; set; }

        public Circle(double radius)
        {
            Radius = radius;
        }

        public double Area => Math.PI * Radius * Radius;

        public void Draw()
        {
            Console.WriteLine($"  radius = {Radius}");
        }
    }
}
