using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleUI
{
    public static class ExceptionLibrary
    {
        public static string GetName()
        {
            Console.Write("Enter your name: ");
            string name = Console.ReadLine();

            if (String.IsNullOrEmpty(name) == true)
            {
                throw new Exception("Name is empty");
            }
            else
            {
                return name;
            }
        }

        public static void GreetByName(string name)
        {
            if (String.IsNullOrEmpty(name) == true)
            {
                throw new ArgumentException("Cannot pass empty name into Greeting.");
            }
            else
            {
                Console.WriteLine($"Welcome {name}!!!");
            }
        }
    }
}
