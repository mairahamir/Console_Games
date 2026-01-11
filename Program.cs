// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");


using System;
using System.Collections.Generic;


class Program{
    static void Main(){
        Console.WriteLine("welcome to Number Guessing Game");
        Console.WriteLine("select a number between 1 to 100 . can you guess it ?");
        Console.WriteLine("Enter Your Guess");


        Random random = new Random();

       int  guessNumber = random.Next(1,100);

        int attempts = 0;
        int userGuess = 0;




        while(userGuess != guessNumber){
        
        userGuess = Convert.ToInt32(Console.ReadLine());

         

        attempts++;

    
        if(userGuess > guessNumber){
        Console.WriteLine("number is bigger . Try Again!"  );
       
       }

       else  if(userGuess < guessNumber){
        Console.WriteLine("number is smaller . Try Again!");
       
       }
       else{
        Console.WriteLine("Congratulations!!" + " "+ userGuess + "=" + guessNumber);
        Console.WriteLine("You Guess The Game In "  + attempts + " "+"attempts");
        break;
       }
        

        if(userGuess != guessNumber){
        if(guessNumber % 2 == 0){
            Console.WriteLine("Hint : Number is Even");
        }else{
            Console.WriteLine("Hint : Number is Odd");
        }
        }
        }


        Console.WriteLine("Press any key to Exit.");
        Console.ReadKey();
    }
}
