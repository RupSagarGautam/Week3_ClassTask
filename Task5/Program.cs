using System;

class Program
{
    static void Main()
    {
        // 1️⃣ Using for loop - Sum from 1 to N
        Console.Write("Enter a number (N): ");
        int n = int.Parse(Console.ReadLine());
        int total = 0;

        for (int i = 1; i <= n; i++)
        {
            total += i;
        }
        Console.WriteLine("Sum from 1 to " + n + " is: " + total);

        Console.WriteLine("\n---");

        // 2️⃣ Using while loop - Print 1 to 20, skip multiples of 4, stop at 15
        int j = 1;
        while (j <= 20)
        {
            if (j == 15)
                break;

            if (j % 4 == 0)
            {
                j++;
                continue;
            }

            Console.WriteLine(j);
            j++;
        }

        Console.WriteLine("\n---");

        // 3️⃣ Using foreach loop - Sum of all elements in an array
        int[] numbers = { 2, 5, 7, 3, 9 };
        int sumArray = 0;

        foreach (int num in numbers)
        {
            sumArray += num;
        }

        Console.WriteLine("Sum of all elements in array: " + sumArray);
    }
}
