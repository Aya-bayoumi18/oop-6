using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_6
{
    internal abstract class Discount
    {
        public abstract decimal CalculateDiscountiscount(decimal price, int quantity);

        public string Name { get; set; }

        protected Discount(string name)
        {
            Name = name;
        }
        public int PercentageDiscount { get; set; }

        //public Discount(string name)
        //{
        //    Name = name;
        //}


    }
}
