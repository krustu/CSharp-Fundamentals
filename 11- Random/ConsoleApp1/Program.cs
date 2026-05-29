using System;

public class Program
{
    public static int ExceptMistakes(String SMT)
    {
        int input;
         while (true)
        {
            string strinGinput = Console.ReadLine();

            if (int.TryParse( strinGinput, out input)) 
                {
                if (input > 10 || input < 1)
                {
                    Console.WriteLine("Please enter a number between 1 and 10.");
                }
                else
                {
                                        return input;
                }
            }
            else
            {

                Console.WriteLine(SMT);
                Console.WriteLine("Please enter a valid number.");
            }
        }
    }

    public static void Main()
    {

        Random num = new Random();
        int randomNumber;
        int input;
        randomNumber = num.Next(1, 11);
        while (true)
        {
            randomNumber = num.Next(1, 11);
            Console.WriteLine("Write Your Number ");
            Console.WriteLine("be carryful! Number changes every time you try!");

            input = ExceptMistakes("Enter your number Again!");
            if (input == randomNumber)
            {
                Console.WriteLine($"Congratulations! You guessed the correct number.{randomNumber}");

                break;
            }
            else
            {
                Console.WriteLine(" Try Else Again! ");
            }

            
        }





        /*  Random num = new Random();
          int randomNumber = num.Next(1, 101);


          while (true)
          {
              randomNumber = num.Next(1, 101);

              Console.WriteLine(randomNumber);
              if (randomNumber == 22)
              {
                  break;  
              }
          } */
    }
}