using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.@interface
{
    internal interface IShape
    {

        double Area { get; }
        void Draw();
        void PrintDetails()
        {
            Console.WriteLine($"Area: {Area}");
        }
    }
}
