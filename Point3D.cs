using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_6
{
    internal class Point3D : IComparable<Point3D> , ICloneable
    {
        public int P1 { get; set; }

        public int P2 { get; set; }
        public int P3 { get; set; }
        public Point3D(int p1, int p2, int p3)
        {
            this.P1 = p1;
            this.P2 = p2;
            this.P3 = p3;
        }
        public Point3D()
        {
            
        }
        public override string ToString()
        {
            return $"“Point Coordinates:( {P1} , {P2} , {P3})";
        }

        public int CompareTo(Point3D other)
        {
            int result = P1.CompareTo(other.P1) ;
            if (result != 0) return result ;

            result = P2.CompareTo(other.P2) ;
            if (result != 0) return result ;

            return -1;
        }

        public object Clone()
        {
           return new Point3D()
           {
               P1 = P1,
               P2 = P2,
               P3 = P3
           };
        }

        public static bool operator ==(Point3D a, Point3D b)
        {
            if (a == b)
                return true;
            else if (a is null || b is null) return false;
            else
                return false;

        }

        public static bool operator !=(Point3D a, Point3D b)
        {
            return !(a == b);

    }   }
}
