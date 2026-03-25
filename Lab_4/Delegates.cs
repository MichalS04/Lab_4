using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_4
{
    internal class Delegates
    {
        public delegate int Storage(int operation);

        public static int Square(int square) => square * square;

        public int RootSquare(int rootsquare) => rootsquare / rootsquare;
        

        public int Reciprocal(int reciprocal)
        {
            return 1 / reciprocal;
        }

        Storage delegate1 = new Storage(Square);
        
    }
}
