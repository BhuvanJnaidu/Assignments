using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("Enter a date to validate (or type 'N' to quit):");

            Console.Write("Year: ");
            string yearInput = Console.ReadLine();
            if (yearInput.ToLower() == "N") break;

            Console.Write("Month: ");
            string monthInput = Console.ReadLine();
            if (monthInput.ToLower() == "N") break;

            Console.Write("Day: ");
            string dayInput = Console.ReadLine();
            if (dayInput.ToLower() == "N") break;

            if (int.TryParse(yearInput, out int year) &&
                int.TryParse(monthInput, out int month) &&
                int.TryParse(dayInput, out int day))
            {
                bool result = isValidDate(year, month, day);
                Console.WriteLine($"Date: {year}-{month:D2}-{day:D2} is {(result ? "valid" : "invalid")}\n");
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter numeric values.\n");
            }
        }
    }

    static bool isValidDate(int year, int month, int day)
    {
        if (month < 1 || month > 12)
            return false;

        int[] daysInMonth = { 31, IsLeapYear(year) ? 29 : 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

        if (day < 1 || day > daysInMonth[month - 1])
            return false;

        return true;
    }

    static bool IsLeapYear(int year)
    {
        return (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
    }
}
