using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Shape
{
    class Rectangle : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }
        public override void Draw()
        {
            Console.WriteLine($"  width {Width}  height {Height}");
        }
        public override double CalculateArea()
        {
            return Width * Height;
        }
    
}
}
