using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Multithreding
{
    internal class Point
    {
        public int X { get; set; }
        public int Y { get; set; }
        public string Name { get; set; }

        public Point(string name, int x, int y)
        {
            Name = name;
            X = x;
            Y = y;
        }

        public override string ToString()
        {
            return $"Point \"{Name}\" ({X};{Y})";
        }
    }
}
