using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Week_29_MiniProject_EntityFrameWork
{
    internal class MenuFunctions
    {
        public void DisplayOptions(string menuName, string[] options)
        {
            if (menuName != "null")
            {
                AddLine();
                Console.WriteLine(menuName);
                AddLine();
            }
            for (int i = 0; i < options.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {options[i]}");
            }
            Console.Write("Select an option: ");
        }

        public string CleanInput(string input)
        {
            input = Regex.Replace(input, "\\s+", " ").Trim().ToLower();

            if (input != "")
            {
                input = char.ToUpper(input[0]) + input.Substring(1);
            }

            return input;
        }

        public void AddLine()
        {
            Console.WriteLine(new string('-', Math.Max(1, Console.WindowWidth - 1)));
        }
    }
}
