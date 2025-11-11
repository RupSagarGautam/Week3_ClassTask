using System;

class AgeCategorySwitch
{
    static void Main(string[] args)
    {
        Console.Write("Enter your age: ");
        int age = Convert.ToInt32(Console.ReadLine());

        string category = age switch
        {
            < 13 => "Child",
            >= 13 and <= 19 => "Teenager",
            _ => "Adult"
        };

        Console.WriteLine(category);
    }
}
