using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_12_OOP01_DEMO
{
    internal struct Point
    {
        public int X { get; set; }
        public int Y { get; set; }

        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }

        public double DistanceFromOrigin()
        {
            return Math.Sqrt(X * X + Y * Y);
        }

        public static void GetMessage()
        {
            Console.WriteLine("Struct Point");
        }
        public override string ToString()
        {
            return $"({X}, {Y})";
        }

    }
}
