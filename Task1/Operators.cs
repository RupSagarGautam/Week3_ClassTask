using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1
{
    public class Operators
    {
        public void Add(int a, int b)
        {
            int sum = a + b;
            Console.WriteLine("The Sum is: "+ sum);
        }
        public void Sub(int a, int b)
        {
            int diff = a - b;
            Console.WriteLine("The Difference is: "+ diff);
        }
        public void Multiply(int a, int b)
        {
            int mul = a * b;
            Console.WriteLine("Multiplication of a and b: "+ mul);
        }
        public void Divide(int a, int b)
        {
            int div = a / b;
            Console.WriteLine("Divide of a/b: "+ div);
        }
        public void oddEvenFinder(int a)
        {
            Console.WriteLine("The Number " + a + " is " + (a % 2 == 0 ? "Even" : "Odd"));
        }
    }
}
