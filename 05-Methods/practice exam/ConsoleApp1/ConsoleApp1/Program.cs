using System;

public class Program
{
    public static bool IsStrong(int damage)
    {
       return damage > 50;
    }
    public static string GetRank(String Player, int points )
    {
        if (points >= 100)
        {
            return "Pro Rank";
        }
        else if (points >= 80)
        {
            return "Master";
            }
        else if (points >= 70)
        {
            return "Legendary";
        }
        else if (points >= 50)
        {
            return "Mythic";
        }
        else
        {
            return "Low Skill";
        }
    }
    public static void PrintRanks(String[] names, int[] points)
    {
        for (int i = 0; i < names.Length; i++)
        {
            string rank = GetRank(names[i], points[i]);
            Console.WriteLine("Player: {0} has Rank: {1}", names[i], rank);
        }
    }
    public static int CalculateDamage(int baseDamage)
    {
        return baseDamage + 20;
    }
    public static void PrintPlayer(string name = "akuma", int points = 66 )
    {
        Console.WriteLine("Nickname: {0} has Points: {1}", name, points);
    }
    public static void Main()
    {
        PrintPlayer();

            int damage = CalculateDamage(99);
            int result = damage * 2;
        
        Console.WriteLine("Damage: {0}", result);

        string[] PLayerNames = { "akuma", "ryu", "ken", "Krustu" };
        int[] Elo = { 00, 07, 20, 100 };
        PrintRanks(PLayerNames, Elo);


        Console.WriteLine("Is the player strong? {0}", IsStrong(40));
    }
}