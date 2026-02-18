using ConsoleApp1.@interface;
using System;

namespace ConsoleApp1
{

    class Rectangle : IShape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public double Area
        {
            get { return Width * Height; }
        }

        public void Draw()
        {
            Console.WriteLine($" width {Width}  height {Height}");
        }
    }

}