using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExaminationSystem.Utils
{
    public class Helper
    {

        public static string GetValidStringInput(string prompt)
        {
            string input;
            do
            {
                Console.Write(prompt);

                input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.Write("input can not be empty");
                }
            } while (string.IsNullOrWhiteSpace(input));
            return input.ToLower();

        }

        public static string GetValidEmailInput(string prompt)
        {
            string email;

            do
            {
                Console.Write(prompt);
                email = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(email) && !email.Contains("@"))
                {
                    Console.WriteLine("input can't be null and should put @");
                }
            } while (string.IsNullOrWhiteSpace(email) || !email.Contains("@"));
            return email.ToLower();
        }

        public static decimal GetValidDecimalInput(string prompt, decimal minValue = 0)
        {
            decimal input;
            bool isParsed;
            do
            {
                Console.Write(prompt);
                isParsed = decimal.TryParse(Console.ReadLine(), out input);
                if (!isParsed)
                {
                    Console.WriteLine("Invalid Number , Try Again.");
                }
                else if (input < minValue)
                {
                    Console.WriteLine($"Value Must Be At Least = {minValue}");
                }
            } while (!isParsed || input < minValue);
            return input;
        }

        public static int GetValidIntInput(string prompt, int minValue = 0)
        {
            int input;
            bool isParsed;
            do
            {
                Console.Write(prompt);
                isParsed = int.TryParse(Console.ReadLine(), out input);
                if (!isParsed)
                {
                    Console.WriteLine("Invalid Number , Try Again.");
                }
                else if (input < 0)
                {
                    Console.WriteLine($"Value Must Be Positave");
                }
            } while (!isParsed || input < 0);
            return input;
        }

        public static bool GetValidBoolInput(string prompt)
        {
            string input;

            do
            {
                Console.Write(prompt);
                input = Console.ReadLine().ToLower().Trim();
                if (input != "y" && input != "n" && input != "yes" && input != "no")
                {
                    Console.WriteLine("enter y/n or yes/no");
                }
            } while (input != "y" && input != "n" && input != "yes" && input != "no");
            return input == "y" || input == "yes";
        }


    }
}
