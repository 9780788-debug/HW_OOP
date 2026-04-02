using System;
using System.Collections.Generic;
using System.Text;

namespace HW_OOP
{
    class Program
    {
        static void Main()
        {
            CharMatrix matrix = new CharMatrix(3);
            matrix.SetElement(0, 0, 'a');
            matrix.SetElement(0, 1, 'b');
            matrix.SetElement(0, 2, 'c');
            matrix.SetElement(1, 0, 'd');
            matrix.SetElement(1, 1, 'e');
            matrix.SetElement(1, 2, 'f');
            matrix.SetElement(2, 0, 'g');
            matrix.SetElement(2, 1, 'h');
            matrix.SetElement(2, 2, 'i');
            Console.WriteLine("Vowel Count: " + matrix.VowelCount);
            Console.WriteLine("Main Diagonal: " + matrix[0]);
            Console.WriteLine("Anti-Diagonal: " + matrix[1]);
            Console.ReadLine();
        }
    }
}
