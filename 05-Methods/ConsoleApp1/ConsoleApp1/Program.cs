using System;
using System.Runtime.Versioning;
class Krustu
{
    static int KrustuKRus(int x)
    {
        int Dem = 20;
        return x + Dem;
    }
    static void myMethod(string Player = "QUAL", int SkillPounts = 100)
    {
        Console.WriteLine(Player);
        Console.WriteLine(Player + "[SHN]" + SkillPounts);
      
    }
    static void Main(string[] args)
    {

        myMethod("doublePunch", 100);
        myMethod("Krustu", 89);
        myMethod("Molly", 76);
        myMethod("Akuma", 66);
        myMethod();
        Console.WriteLine(KrustuKRus(10));
    }
}

