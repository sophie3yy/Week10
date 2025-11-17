using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Is the lecture topic interesting? (y/n)");
        char interesting = char.Parse(Console.ReadLine());

        Console.WriteLine("Does one of your friends join? (y/n)");
        char friend = char.Parse(Console.ReadLine());

        Console.WriteLine("Do you have problems with the assignment? (y/n)");
        char problems = char.Parse(Console.ReadLine());

        bool go = (interesting == 'y') && (friend == 'y' || problems == 'y');

        if (go)
        {
            Console.WriteLine("Go.");
        }
        else
        {
            Console.WriteLine("Stay.");
        }
    }
}