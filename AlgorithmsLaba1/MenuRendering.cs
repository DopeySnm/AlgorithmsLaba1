using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmsLaba1
{
    class MenuRendering
    {
        private int SelectedIndex;
        private string[] Options;
        private string TopContents;
        private string DownContent;
        public MenuRendering(string[] options, string topContents, string downContent)
        {
            this.Options = options;
            this.SelectedIndex = 0;
            this.TopContents = topContents;
            this.DownContent = downContent;
        }
        public int Run(ref int index)
        {
            ConsoleKey keyPressed;
            do
            {
                Console.Clear();
                Console.WriteLine(TopContents);
                DisplayOptions();

                ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                keyPressed = keyInfo.Key;

                switch (keyPressed)
                {
                    case ConsoleKey.UpArrow:
                        SelectedIndex--;
                        if (SelectedIndex == -1)
                        {
                            SelectedIndex = Options.Length - 1;
                        }
                        break;
                    case ConsoleKey.DownArrow:
                        SelectedIndex++;
                        if (SelectedIndex == Options.Length)
                        {
                            SelectedIndex = 0;
                        }
                        break;
                    case ConsoleKey.Escape:
                        return -2;
                }
            } while (keyPressed != ConsoleKey.Enter);
            return SelectedIndex;
        }
        public void DisplayOptions()
        {
            for (int i = 0; i < Options.Length; i++)
            {
                string currentOption = Options[i];
                if (i == SelectedIndex)
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.BackgroundColor = ConsoleColor.Green;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.BackgroundColor = ConsoleColor.Black;
                }
                Console.WriteLine($"{currentOption}");
            }
            Console.ResetColor();
            Console.WriteLine($"\n{DownContent}");
        }
    }
}
