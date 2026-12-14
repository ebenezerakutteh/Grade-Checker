using System;

namespace Grade_checker;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello,welcome to your student portal.Enter your grade here:");
        char grade = Convert.ToChar(Console.ReadLine());
        switch (grade){
            case 'A':
            Console.WriteLine("Excellent");
            break;
            case 'B':
            Console.WriteLine("Very Good");
            break;
            case 'C':
            Console.WriteLine("Good");
            break;
            case 'D':
            Console.WriteLine("Pass");
            break;
            case 'F':
            Console.WriteLine("Pass");
            break;
            default:
            Console.WriteLine("Invalid Grade");
            break;
        }
        
    }
}