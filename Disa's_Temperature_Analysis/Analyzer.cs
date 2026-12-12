using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Disa_s_Temperature_Analysis
{
    internal class Analyzer
    {

        public List<string> fullmonthWeekdays { get; private set; }
        = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday",       "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday",              "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday",              "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday",   "Monday", "Tuesday", "Wednesday"   ]; // 31 weekdays for the temperature in fullmonthTemperatures

        public List<int> fullmonthTemperatures { get; private set; } 
        = [31, 30, 29, 28, 27, 26, 25, 24, 23, 22, 21, 20, -19, 18, -17, 16, 15, 14, -13, 12, 11, 10, 9, 8, 7, 6, 5, 4, 3, 2, 1];





        public void DisplayList() // Method for displaying the temperature along with weekday and date 
        {

            for (int i = 0; i < fullmonthTemperatures.Count && i < fullmonthWeekdays.Count; i++)
            {

                Console.WriteLine($"Temperature: {fullmonthTemperatures[i]} [{fullmonthWeekdays[i]}] [{i + 1}/05-2026]");
            }
        }

        public void ReverseDisplayList() // Displays list but in reverse
        {
            for (int i = fullmonthTemperatures.Count - 1; i >= 0; i--)
            {

                Console.WriteLine($"Temperature: {fullmonthTemperatures[i]} [{fullmonthWeekdays[i]}] [{i + 1}/05-2026]");
            }
        }

        public void MiddleTemperature()
        {
            int allTemperaturescombined = 0; // Starting value for the values of all temperatures combined. (Starts at 0)
            int divisionOfallNumbers = fullmonthTemperatures.Count; // Keeps track of how many items are in the list (Right now 31) --> Will be used for calculating the middle value further down below
            int result = 0; // The variable where we will store the final value after the calculation of middle value

            

            for (int i = 0; i < fullmonthTemperatures.Count; i++) // For every value in list labeled fullmonthTemperatures....
            {
                Console.WriteLine($"Combine: {allTemperaturescombined}"); // Print out its current value (starts at 0)
                
                Console.WriteLine($"Combine + new value = {allTemperaturescombined} + {fullmonthTemperatures[i]}"); // Show its current value and what it's gonna be added with next (Next value from the list)
                
                allTemperaturescombined += fullmonthTemperatures[i]; // Adding the new value onto the variable
                
                Console.WriteLine($"Combine = {allTemperaturescombined}"); // Printing out the new value
            }

            result = (allTemperaturescombined / (divisionOfallNumbers)); // When all values in the list have been added, divide them by the number of items that was in that list. (Right now, 31)
            Console.WriteLine($"Middle Temperature: {result}"); // Printing out the middle temperature

        }

        public void WarmestDay() // Complete!
        {
            int highestValue = 0;
            string highestValue_weekDay = "";
            int highestValue_date = 0;

            Console.WriteLine($"highestValue: {highestValue}");

            for (int i = 0; i < fullmonthTemperatures.Count; i++)
            {

                if (highestValue < fullmonthTemperatures[i])
                {
                    Console.WriteLine($"highestValue: {highestValue} fullmonthTemperatures[i]: {fullmonthTemperatures[i]} [HIT]");

                    highestValue = fullmonthTemperatures[i];
                    highestValue_weekDay = fullmonthWeekdays[i];
                    highestValue_date = i +1; // + 1 because i starts at 0


                }

                else if (highestValue > fullmonthTemperatures[i])
                {
                    Console.WriteLine($"highestValue: {highestValue} fullmonthTemperatures[i]: {fullmonthTemperatures[i]} [MISS]");
                }
            }

            string highestValue_date_String;

            if (  (highestValue_date -1) < 10) // -1 because we increased its value by 1 before and just wants its value to be -1 in this specific calculation
            {
                highestValue_date_String = ($"{highestValue_date:D2}");

                Console.WriteLine();
                Console.WriteLine($"Warmest temperature: {highestValue}");
                Console.WriteLine($"Highest value: {highestValue} was hit on a {highestValue_weekDay} on the {highestValue_date_String}/05-2026");
            }

            else if (highestValue_date > 9)
            {
                Console.WriteLine();
                Console.WriteLine($"Warmest temperature: {highestValue}");
                Console.WriteLine($"Highest value: {highestValue} was hit on a {highestValue_weekDay} on the {highestValue_date}/05-2026");
            }
        }


















        public void ColdestestDay() // I took a break, I'll be back!
        {            
            int lowestValue = 0;
            string lowestValue_weekDay = "";


            for (int i = 0; i < fullmonthTemperatures.Count; i++)
            {
                //Console.WriteLine(fullmonthTemperatures[i]);

                if (lowestValue > fullmonthTemperatures[i])
                {
                    lowestValue = fullmonthTemperatures[i]; // Keep track of what week day and date too!

                    lowestValue_weekDay = fullmonthWeekdays[i];
                    Console.WriteLine($"lowestValue: {lowestValue} fullmonthTemperatures[i]: {fullmonthTemperatures[i]} [HIT]");
                }
                
                Console.WriteLine($"lowestValue: {lowestValue} fullmonthTemperatures[i]: {fullmonthTemperatures[i]} [MISS]");

                
            }

            Console.WriteLine($"Lowest value: {lowestValue} was hit on a {lowestValue_weekDay}");
        }











        public void ExceedingValue(int temperatureLimit)
        {
            int valueFoundCounter = 0;


            for (int i = 0; i < fullmonthTemperatures.Count; i++)
            {

                int date_within_given_limit = 0;
                string date_within_given_limit_String;


                if (temperatureLimit < 0 && temperatureLimit > fullmonthTemperatures[i])
                {
                    date_within_given_limit = i + 1; // + 1 because index starts at 0

                    if ((date_within_given_limit - 1) < -10) // -1 because we increased its value by 1 before and just wants its value to be -1 in this specific calculation
                    {
                        valueFoundCounter++;
                        date_within_given_limit_String = ($"{date_within_given_limit:D2}");
                        Console.WriteLine($"Temperature: {fullmonthTemperatures[i]} Weekday: {fullmonthWeekdays[i]} Date: {date_within_given_limit_String + 1}/05-2026");
                    }

                    else if (date_within_given_limit > -9)
                    {
                        valueFoundCounter++;
                        Console.WriteLine($"Temperature: {fullmonthTemperatures[i]} Weekday: {fullmonthWeekdays[i]} Date: {date_within_given_limit + 1}/05-2026");
                    }



                }



                else if (temperatureLimit > 0 && temperatureLimit < fullmonthTemperatures[i])
                {
                    date_within_given_limit = i + 1;

                    if ((date_within_given_limit - 1) < 10) // -1 because we increased its value by 1 before and just wants its value to be -1 in this specific calculation
                    {
                        valueFoundCounter++;
                        date_within_given_limit_String = ($"{date_within_given_limit:D2}");
                        Console.WriteLine($"Temperature: {fullmonthTemperatures[i]} Weekday: {fullmonthWeekdays[i]} Date: {date_within_given_limit_String}/05-2026");
                    }

                    else if (date_within_given_limit > 9)
                    {
                        valueFoundCounter++;
                        Console.WriteLine($"Temperature: {fullmonthTemperatures[i]} Weekday: {fullmonthWeekdays[i]} Date: {date_within_given_limit}/05-2026");
                    }
                }
            }


            if (valueFoundCounter == 0)
            {
                Console.WriteLine("Nothing was found within those limits");
            }
        }












        public override string ToString()
        {

            return ($"{fullmonthTemperatures}");
        }





        




    }
}
