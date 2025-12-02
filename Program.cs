using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace OOP_6
{
    internal class Program
    {

        static void Main(string[] args)
        {
            #region project 1 
            //Point3D P = new Point3D(10, 10, 10);
            //Console.WriteLine(P.ToString());


            //Console.WriteLine("plz enter P1");
            //int x1 = ReadInt("X1"), y1 = ReadInt("Y1"), z1 = ReadInt("Z1");

            //Console.WriteLine("plz enter P2");
            //int x2 = ReadInt("X1"), y2 = ReadInt("Y1"), z2 = ReadInt("Z1");

            //Point3D P1 = new Point3D(x1, y1, z1);
            //Point3D P2 = new Point3D(x2, y2, z2);

            //Console.WriteLine(P1);
            //Console.WriteLine(P2);

            //if (P1 == P2)
            //    Console.WriteLine("two points are equal");
            //else Console.WriteLine("two points are not equal");

            //Point3D[] points =
            //{
            //    new Point3D(5,5,5),
            //    new Point3D(1,5,5),
            //    new Point3D(10,10,10)
            //};

            //Array.Sort(points);
            //Console.WriteLine("\nSorted points (by X, then Y, then Z):");
            //for (int i = 0; i < points.Length; i++)
            //{
            //    Console.WriteLine(points[i]);
            //}

            //P2 = (Point3D)P1.Clone();
            //Console.WriteLine("after deep copy");
            //Console.WriteLine(P1);
            //Console.WriteLine(P2);
            #endregion

            #region Project 2
            // double x = 5, y = 25;


            // double result = Maths.Subtract(x, y);
            // Console.WriteLine(result);

            //  result = Maths.Add(x, y);
            // Console.WriteLine(result);

            //result = Maths.Multiply(x, y);
            // Console.WriteLine(result);

            // result = Maths.Divide(x, y);
            // Console.WriteLine(result);
            #endregion

            #region Project 3
            decimal price = 100m;
            int quantity = 5;


            Discount percentage = new PercentageDiscount(10);
            Discount flat = new FlatDiscount(50);
            Discount buyone = new BuyOneGetOneDiscount();


            Console.WriteLine($"Price per item: ${price}, Quantity: {quantity}\n");
            Console.WriteLine($"{percentage.Name}: ${percentage.CalculateDiscountiscount(price,quantity)}");
            Console.WriteLine($"{flat.Name} : ${flat.CalculateDiscountiscount(price, quantity)}");
            Console.WriteLine($"{buyone.Name}: ${buyone.CalculateDiscountiscount(price, quantity)} discount");


            #endregion

        }

        #region method for project 1
        private static int ReadInt(string s)
        {
            int value;

            while (true)
            {
                Console.Write($"{s}: ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out value))
                    return value;
                else
                    Console.WriteLine("Invalid input, please enter an integer.");
            }
        }
        #endregion

    }
}
