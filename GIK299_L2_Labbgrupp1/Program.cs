using Disa_s_Temperature_Analysis;

Analyzer analyzerTool = new Analyzer();

analyzerTool.RandomTemps_Generator(); // Generates 31 new and random temperatures everytime the application is started up

bool playing = true;

while (playing)
{
    Console.WriteLine("Welcome to the analyzer!");
    Console.WriteLine("To use the analyzer tool press corresponding option number:");
    Console.WriteLine("(Display temperatures for may Month) [1]");
    Console.WriteLine("(Display middle temperature of the month) [2]");
    Console.WriteLine("(Display warmest day of the month) [3]");
    Console.WriteLine("Display the coldest day of month) [4]");
    Console.WriteLine("(Display the median value of the month) [5]");
    Console.WriteLine("(Display the warmest to coldest day chronologically) [6]");
    Console.WriteLine("(Display the days exceeding a given temperature) [7]");
    Console.WriteLine("(Display the temperature for a given date and two days around it) [8]");
    Console.WriteLine("(Display the most common temperature of the month) [9]");
    Console.WriteLine("(Exit application) [10]");

    Console.WriteLine(); // Creates an empty row

    Console.Write("Type here: ");

    switch (Console.ReadLine()?.Trim())
    {
        case "1":
            Console.Clear();
            Console.Write("\x1b[2J\x1b[3J\x1b[H"); // Properly makes sure that the terminal is fully cleared

            analyzerTool.DisplayList();

            Console.WriteLine(); // Empty row

            Console.Write("Press enter to continue: ");
            Console.ReadLine();

            Console.Clear();

            break;

        case "2":
            Console.Clear();
            Console.Write("\x1b[2J\x1b[3J\x1b[H");

            analyzerTool.AverageTemperature();

            Console.WriteLine(); // Empty row

            Console.Write("Press enter to continue: ");
            Console.ReadLine();
            Console.Clear();
            break;

        case "3":
            Console.Clear();
            Console.Write("\x1b[2J\x1b[3J\x1b[H");

            analyzerTool.WarmestDay();

            Console.WriteLine(); // Empty row

            Console.Write("Press enter to continue: ");
            Console.ReadLine();
            Console.Clear();
            break;

        case "4":
            Console.Clear();
            Console.Write("\x1b[2J\x1b[3J\x1b[H");

            analyzerTool.ColdestDay();


            Console.WriteLine(); // Empty row

            Console.Write("Press enter to continue: ");
            Console.ReadLine();
            Console.Clear();
            break;

        case "5":
            Console.Clear();
            Console.Write("\x1b[2J\x1b[3J\x1b[H");

            analyzerTool.CalculateMedianValue();
            Console.WriteLine();

            Console.Write("Press enter to continue: ");
            Console.ReadLine();
            Console.Clear();
            break;

        case "6":
            Console.Clear();
            Console.Write("\x1b[2J\x1b[3J\x1b[H");

            Console.WriteLine("Temperatures in chronological order: ");
            Console.WriteLine();

            Console.WriteLine("Please press {2] for values starting from highest and [1] for starting from the lowest: ");

            int userPreferred_startingDirection;
            while (!int.TryParse(Console.ReadLine(), out userPreferred_startingDirection) || (userPreferred_startingDirection != 1) && (userPreferred_startingDirection != 2))
            {
                Console.Clear();
                Console.WriteLine("[ERROR] Please press {2] for values starting from highest and [1] for starting from the lowest: ");
            }
            analyzerTool.ChronologicalOrder(userPreferred_startingDirection);

            Console.WriteLine();
            Console.Write("Press enter to continue: ");
            Console.ReadLine();
            Console.Clear();
            break;

        case "7":
            Console.Clear();
            Console.Write("\x1b[2J\x1b[3J\x1b[H");

            Console.WriteLine("Please give a maximum limit of allowed temperatures to be displayed: ");

            int userMaxtempLimit_Input = 0;

            while (!int.TryParse(Console.ReadLine(), out userMaxtempLimit_Input))
            {
                Console.Clear();
                Console.WriteLine("[ERROR] Input was not an integer");
                Console.WriteLine("Please give a maximum limit of allowed temperatures to be displayed: ");
            }


            analyzerTool.ExceedingValue(userMaxtempLimit_Input);

            Console.WriteLine(); // Empty row

            Console.Write("Press enter to continue: ");
            Console.ReadLine();
            Console.Clear();

            break;

        case "8":
            Console.Clear();
            Console.Write("\x1b[2J\x1b[3J\x1b[H");

            analyzerTool.DisplayTemperaturesAroundDay();

            Console.WriteLine(); // Empty row

            Console.Write("Press enter to continue: ");
            Console.ReadLine();
            Console.Clear();
            break;

        case "9":
            Console.Clear();
            Console.Write("\x1b[2J\x1b[3J\x1b[H");

            analyzerTool.DisplayMostCommonTemperatures();

            Console.WriteLine(); // Empty row

            Console.Write("Press enter to continue: ");
            Console.ReadLine();
            Console.Clear();
            break;

        case "10":
            Console.Clear();
            Console.Write("\x1b[2J\x1b[3J\x1b[H");

            playing = false;
            Console.WriteLine("Session Terminated");
            break;
        
        default:
            Console.Clear();
            Console.WriteLine("Invalid menu option, try again!");

            break;
    }
}


















