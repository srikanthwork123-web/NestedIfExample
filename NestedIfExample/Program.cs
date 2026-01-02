using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NestedIfExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             *Nested if
In c#.Net nested if or if else or else if works one inside another if or else if statement(s).
Syntax:
if (condition) {
if (condition)
{
Statements;
} 
}
            */

            //in one if condition inside if you write another if condition we called this as nested if .

            int a = 100;
            int b = 200;
            if (a == 100)
            {
                //condition inside condtion
                if (b == 200)
                {
                    Console.WriteLine("Value of a is 100 and b is 200");
                }
            }
            Console.ReadLine();

        }
    }
}
