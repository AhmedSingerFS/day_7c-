using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Car
    {
        #region property
        public int Id { get; set; }
        public string Brand { get; set; }
        public decimal Price { get; set; }
        #endregion


        #region  ctor
        public Car(int id, string brand, decimal price)
        {
            Id = id;
            Brand = brand;
            Price = price;
        }
        public Car()
        {
            Brand = "BMW";
        }
        public Car(int id) : this(id, "BMW", 2000000) { }
        public Car(int id, string brand) : this(id, brand, 2000000) { }

        #endregion
        public override string ToString()
        {
            return $" Id={Id}, Brand={Brand}, Price={Price}" ;
        }
    }

}
