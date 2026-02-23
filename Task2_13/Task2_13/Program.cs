// See https://aka.ms/new-console-template for more information
using System;
using System.Threading.Tasks.Sources;

class Program
{
    public static void Main(string[] args)
    {
        Console.Write("Enter the score:");
        int score = Convert.ToInt32(Console.ReadLine());
        if( score >= 100)
        {
            Console.WriteLine("Level up");
        }
        else if(score >= 50)
        {
            Console.WriteLine("Keep Going");
        }
        else
        {
            Console.WriteLine("Try Again");
        }
    }
}
