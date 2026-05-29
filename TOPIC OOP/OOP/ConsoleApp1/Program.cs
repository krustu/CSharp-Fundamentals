using System;

public class Program
{
    public static void Main()
    {
        Player a = new Player();
        a.Name = "Krustu";
        a.Level = 5;
        Console.WriteLine($"Name: {a.Name}");
        Console.WriteLine($"LVL: { a.Level}");
      
    }
}


public class Player
{
    private string name;
    private int lvl;
    public string Name 
    {
        get
        {    
            return name;
        }
        set
        {
            if (value.Length >= 3)
            {
                name = value;
            }
            
        }
    
    }
    public int Level 
    {
        get 
        { 
            if (lvl <= 1)
            {
                return 1;
            }
            return lvl;
        }

        set
        {
            lvl = value;
        }
    }

}