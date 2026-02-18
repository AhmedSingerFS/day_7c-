using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Imovable
{
    class Car : IMovable
    {
        public string Brand { get; set; }

        public Car(string brand)
        {
            Brand = brand;
        }

        public void Move()
        {
            Console.WriteLine($"{Brand}");
        }
    }
}
