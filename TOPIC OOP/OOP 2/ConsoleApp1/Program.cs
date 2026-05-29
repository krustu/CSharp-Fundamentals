using System;
using System.Numerics;

public class Program
{
    public static void Main()
    {
        /* Player krustu = new Player
         {
             Name = "John",
             Health = 100,
             Level = 1,
             Damage = 10.5f
         };

         ShowInfo(krustu);



         Player Molly = new Player
         {
             Name = "Molly",
             Health = 120,
             Level = 2,
             Damage = 15.0f
         };
         ShowInfo(Molly);
        */

        Player p1 = new Player("Bob", 100, 1, 10.5f);
        //Player p2 = new Player("KRsutu", 100, 2, 15.0f );
        while (true)
        {
            p1.ShowInfo();
          
            p1.TakeDamage(20);
           
            p1.Heal(13);
            
            p1.LevelUp();
         
            p1.ShowInfo();
            Console.ReadKey();
        }
    }
    
}
public class Player
{
    private string name;
    private int hp;
    private int level;
    private float dmg;
    public int armor;
    public string Name 
    {
        get
        {
            if (name.Length <= 2)
            {
                return "No Name";
            }
            else
            {
                return name;
            }
        } 
        set
        { 
            name = value; 
        } 
    }
    public int Health 
    {  
        get
        { 
            return hp; 
        }
        set
        {
            if (value < 0)
            {
                hp = 0;
            }
            else 
            hp = value; 
        }
    }
    public int Level { get; set; }
    public float Damage { get; set; }
    public Player (String name, int hp, int level, float dmg )
    {
        this.Name = name;
        this.Health = hp;
        this.Level = level;
        this.Damage = dmg;
        this.armor = 0;
    }
    public void TakeDamage(float damage)
    {
        while (this.armor <= 1)
        {
            this.armor -= (int)damage;
            if (this.armor <= 0)
                this.Health -= (int) damage;

            break;

        }
        
    }
    public void Heal(int amount)
    {
        if (this.Health == 100)
        {
            Console.WriteLine("You are already at full health!");
            return;
        }
        else
        {
            this.Health += amount;
        }
    }
    public void LevelUp()
    {
        this.Level++;
        this.Damage += 5.0f;
        this.armor += 20;
    }
    
    public void ShowInfo()
    {
        Console.WriteLine($"Name: {this.Name}");
        Console.WriteLine($"Health: {this.Health}");
        Console.WriteLine($"Level: {this.Level}");
        Console.WriteLine($"Damage: {this.Damage}");
        Console.WriteLine($"Current armour: {this.armor}");
        Console.WriteLine($"-----------------------------");
    }
}