using System;
class Krustu
{
    static void Main(string[] args)
    {
        Console.WriteLine("Student Profile");
        Console.WriteLine("Name and Surname: " );
        string A = Console.ReadLine();

        Console.WriteLine("Age: ");
        int B = int.Parse(Console.ReadLine());

        Console.WriteLine("Height: ");
        double C = double.Parse(Console.ReadLine());

        Console.Write("Are you student? ( Yes / No ) ");
        String D = Console.ReadLine().ToLower();
        bool result = D == "yes" || D == "no";
    }
}

//int num = 1000;
//double price = 45.3;
//char symbol = 'A';
//bool tru = true;
//string name = "Rysbek KRustu";

//Console.WriteLine("string: " + name);
//Console.WriteLine("char: " + symbol);
//Console.WriteLine("Int: " + num);
//Console.WriteLine("price: " + price);
//Console.WriteLine("Bool: " + tru);
// /n perevod stroku