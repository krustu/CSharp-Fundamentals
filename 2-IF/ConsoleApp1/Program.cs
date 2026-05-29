using System;
using System.ComponentModel.Design;
class Krustu
{
    static void Main(string[] args)
    {
        Console.WriteLine(" Write the number; ");
        string ans = Console.ReadLine();
        if (int.TryParse(ans, out int num))
        {
            if (num > 0)
            {
                Console.WriteLine(" Positive number :" + num);
            }
            else if (num < 0)
            {
                Console.WriteLine(" Negative number :" + num);

            }
            else
            {
                Console.WriteLine("zero");
            }
        
        }
        else { Console.WriteLine("WRITE NUMBER ");
        }
    }
}
//if (int.TryParse(ans, out int num))

