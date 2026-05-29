using System;
using System.Net.Security;
class Krustu
{
    static void Main(string[] args)
    {
        int attempts = 5;
        Console.WriteLine("Enter your Password");
        while (attempts > 0)
        {
            string A = Console.ReadLine();
            if (A == "Krustu")
            {
                Console.WriteLine(" Success! ");
                break;
            }

            else
            {
                attempts--;
                Console.WriteLine("incorrect! Write again ( attempts left: " + attempts + ")");
               
                if (attempts == 0)
                {
                    Console.WriteLine(" no more attempts ");
                }
            }
        }
    }
}

