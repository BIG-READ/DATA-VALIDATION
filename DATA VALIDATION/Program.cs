using System;
class Program
{
    static bool isValidHour(int  hour) //method to check if hours are valid (0 to 23)

    {
        return hour >= 0 && hour <= 23;
    }
    static bool isValidMinutes(int minutes)
    {
        return minutes >= 0 && minutes <= 59;
    }
    static void Main(string[] args)
    {
        Console.WriteLine("What time it is?");
        Console.Write("Enter hour: ");
        int hour = int.Parse(Console.ReadLine());
        Console.Write("Enter minutes: ");
        int minutes = int.Parse(Console.ReadLine());
        
        if (isValidHour(hour) && isValidMinutes(minutes))
        {
            Console.WriteLine($"The time is {hour:D2}:{minutes:D2}"); //i will add break if i want it that it stop only when the valid input is given
        }      //What i intended is that i want to make it ask until it reaches the valid i.e i will be using while add the beginning of the program
        else
        {
            Console.WriteLine("Incorrect time!");
        }
    }
}