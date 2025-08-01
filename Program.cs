using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Act._8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number as string: ");
            string  input = Console.ReadLine();

            if (int.TryParse(input, out int number))
            {
                Console.WriteLine($"Result after adding to 10: {number + 10}");


            }
            else
            {
                Console.WriteLine("Invalid input.Only digits allowed.");
            }
        }
    }
}
