using System;
using System.Globalization;

namespace miniproject
{
    public class InputValidator
    {
        public static string ReadText(string message)
        {
            string value;

            do
            {
                Console.Write(message);
                value = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(value))
                    Console.WriteLine("Input cannot be empty.");

            } while (string.IsNullOrWhiteSpace(value));

            return value.Trim();
        }

        public static int ReadInt(string message)
        {
            int value;

            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out value))
                    return value;

                Console.WriteLine("Enter a valid number.");
            }
        }

        public static decimal ReadAmount(string message)
        {
            decimal value;

            while (true)
            {
                Console.Write(message);

                if (decimal.TryParse(Console.ReadLine(), out value)
                    && value > 0)
                    return value;

                Console.WriteLine(
                    "Enter an amount greater than zero.");
            }
        }

        public static DateTime ReadDate()
        {
            DateTime date;

            while (true)
            {
                Console.Write("Enter date (yyyy-MM-dd): ");

                if (DateTime.TryParseExact(
                    Console.ReadLine(),
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out date) && date.Date <= DateTime.Today)
                {
                    return date;
                }

                Console.WriteLine(
                    "Enter a valid date not in the future.");
            }
        }
    }
}