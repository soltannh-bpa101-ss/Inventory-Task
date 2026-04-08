using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp8
{
    public class Product
    {
        public string Name { get; set; }
        public double Price { get; set; }

        public Product(string name, double price)
        {
            Name = name;
            Price = price;
        }
        public override string ToString()
        {
            return $"mehsul: {Name} - qiymet: {Price} AZN";
        }
    }
}
