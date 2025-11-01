
using System;
class Program
{
    static void Main()
    {
        int poäng = 0;
        Console.WriteLine("Hi! Welcome to Reesha´s frågesport.");
        Console.WriteLine("1. Vad är viktigast för att lyckas?");
        Console.WriteLine("A. Tur");
        Console.WriteLine("B. Hård Arbete"); // rätt svar
        Console.WriteLine("C. Rätt kontakter");
        string choice1 = Console.ReadLine().ToLower().Trim();
        choice1 = choice1.Replace(".", "").Replace(",", "");

        if (choice1 == "b" || choice1 == "hård arbete" || choice1 == "hårdarbete")
        {
            poäng +=2;
            Console.WriteLine("Bra jobbat, Rätt svar");
        }

        else
        {
            Console.WriteLine("Fel svar");
        }




        Console.WriteLine("2. Vad styr mest hur vi tänker?");
        Console.WriteLine("A. Känslor");
        Console.WriteLine("B. Logik");
        Console.WriteLine("C. Erfarenhet");
        string choice2 = Console.ReadLine().ToLower().Trim();
        choice2 = choice2.Replace(".", "").Replace(",", "");
        if (choice2 == "a" || choice2=="känslor" )
        {
            poäng += 2;
            Console.WriteLine("Snyggt, Rätt svar");
        }

        else
        {
            Console.WriteLine("fel svar");
        }



        Console.WriteLine("3.Vad betyder mest i ett vänskapsförhållande?");
        Console.WriteLine("A. Ärlighet");
        Console.WriteLine("B. Lojalitet");
        Console.WriteLine("C. Humor ");
        string choice3 = Console.ReadLine().ToLower().Trim();
        choice3 = choice3.Replace(".","").Replace(",","");
        if (choice3 == "a" || choice3== "ärlighet")
        {
            poäng += 2;
            Console.WriteLine("Bra Jobbat, Rätt svar");
        }
        else
        {
            Console.WriteLine("Fel Svar");
        }


        Console.WriteLine($"Du fick {poäng} poäng");
        if (poäng <=2)
        {
            Console.WriteLine("Icke godkänd, du har ingen alls koll på frågorna.");
        }
        else if(poäng<=4)
        {
            Console.WriteLine("Godkänt,men bheövs plugga lite mer.");
        }
        else
        {
            Console.WriteLine("Grattis, Väl godkänt");
        }


          Console.WriteLine("Tryck valfri tangent för att avsluta program");
          Console.ReadLine();

    }

}