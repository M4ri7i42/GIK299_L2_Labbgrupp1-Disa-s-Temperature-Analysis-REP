using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace Disa_s_Temperature_Analysis
{
    internal class Analyzer
    {

        public List<string> FullMonthWeekdays { get; private set; }
        = 
        [
            "Friday", "Saturday", "Sunday",
            "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday",
            "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday",
            "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday",
            "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"
        ]; // 31 weekdays for the temperature in FullMonthTemperatures


        public List<int> FullMonthTemperatures { get; private set; }
            = [14, 1, 29, 31, -1, 26, 25, 24, 23, 22, 21, 20, -19, 18, -17, 16, 15, 14, -13, 12, 11, 10, 9, 8, 7, 6, 5, 4, 3, 2, 30];



        public void DisplayList() // Method for displaying the temperature along with weekday and date 
        {

            for (int i = 0; i < FullMonthTemperatures.Count && i < FullMonthWeekdays.Count; i++)
            {
                Console.WriteLine($"Temperature: {FullMonthTemperatures[i]} [{FullMonthWeekdays[i]}] [{i + 1}/05-2026]");
            }
        }

        //public void ReverseDisplayList() // Displays list but in reverse
        //{
        //    for (int i = FullMonthTemperatures.Count - 1; i >= 0; i--)
        //    {
        //        Console.WriteLine($"Temperature: {FullMonthTemperatures[i]} [{FullMonthWeekdays[i]}] [{i + 1}/05-2026]");
        //    }
        //}
        //                                                  [DELETE?]


        public void AverageTemperature() 
        {
            int allTemperaturescombined = 0; // Starting value for the values of all temperatures combined. (Starts at 0)
            double divisionOfallNumbers = FullMonthTemperatures.Count; // Keeps track of how many items are in the list (Right now 31) --> Will be used for calculating the average temperature value further down below
            double result; // The variable where we will store the final value after the calculation of average temperature value
            
            for (int i = 0; i < FullMonthTemperatures.Count; i++) // For every value in list labeled fullmonthTemperatures....
            {
                Console.WriteLine($"Combine: {allTemperaturescombined}"); // Print out its current value (starts at 0)
                
                Console.WriteLine($"Combine + new value = {allTemperaturescombined} + {FullMonthTemperatures[i]}"); // Show its current value and what it's gonna be added with next (Next value from the list)
                
                allTemperaturescombined += FullMonthTemperatures[i]; // Adding the new value onto the variable
                
                Console.WriteLine($"Combine = {allTemperaturescombined}"); // Printing out the new value
            }

            result = (allTemperaturescombined / (divisionOfallNumbers)); // When all values in the list have been added, divide them by the number of items that was in that list. (Right now, 31)
            Console.WriteLine($"Middle Temperature: {result:F2}"); // Printing out the average temperature

        }

        public void WarmestDay() // Complete! 
        {


            int highestValue = FullMonthTemperatures[0];

            Console.WriteLine($"highestValue: {highestValue}");

            for (int i = 1; i < FullMonthTemperatures.Count; i++)
            {

                if (highestValue < FullMonthTemperatures[i])
                {
                    Console.WriteLine($"highestValue: {highestValue} fullmonthTemperatures[i]: {FullMonthTemperatures[i]} [HIT]");

                    highestValue = FullMonthTemperatures[i];

                }
                else if (highestValue > FullMonthTemperatures[i])
                {
                    Console.WriteLine($"highestValue: {highestValue} fullmonthTemperatures[i]: {FullMonthTemperatures[i]} [MISS]");
                }
            }
            Console.WriteLine();
            Console.WriteLine($"Warmest temperature: {highestValue}°C");
            Console.Write($"Warmest days: ");
            for (int j = 0; j < FullMonthTemperatures.Count; j++)
            {
                if (highestValue == FullMonthTemperatures[j])
                {
                    Console.Write($"{FullMonthWeekdays[j]} {j + 1:D2}/05-2026 ");
                }
            }
        }
        
        public void ColdestDay() // Complete! 
        {            
            int lowestValue = FullMonthTemperatures[0];
            
            for (int i = 1; i < FullMonthTemperatures.Count; i++)
            {
                //Console.WriteLine(fullmonthTemperatures[i]);

                if (lowestValue > FullMonthTemperatures[i])
                {
                    lowestValue = FullMonthTemperatures[i]; // Keep track of what week day and date too!
                    
                    Console.WriteLine($"lowestValue: {lowestValue} fullmonthTemperatures[i]: {FullMonthTemperatures[i]} [HIT]");
                }
                
                Console.WriteLine($"lowestValue: {lowestValue} fullmonthTemperatures[i]: {FullMonthTemperatures[i]} [MISS]");
                
            }
            Console.WriteLine();
            Console.WriteLine($"Coldest temperature: {lowestValue}°C");
            Console.Write($"Coldest days: ");
            for (int j = 0; j < FullMonthTemperatures.Count; j++)
            {
                if (lowestValue == FullMonthTemperatures[j])
                {
                    Console.Write($"{FullMonthWeekdays[j]} {j + 1:D2}/05-2026 ");
                }
            }
        }



       // public static double Median(List<int> fullmonthTemperatures) //Uses LINQ 
       // {
       //     var sorted = fullmonthTemperatures.OrderBy(n => n).ToList();

       //     int mid = sorted.Count / 2;


       //     return sorted.Count % 2 == 0
       //? (sorted[mid - 1] + sorted[mid]) / 2.0
       //: sorted[mid];
       // }

        public void ShowAllTemperatures()
        {
            Console.WriteLine(string.Join(", ", FullMonthTemperatures));


        }

        public void CalculateMedianValue()  
        {

            
            List<int> sortedList = SortTemperatures2();
            float value; 
            if (sortedList.Count % 2 == 0)
            {
                value = (FullMonthTemperatures[sortedList[sortedList.Count / 2 - 1]] + 
                         FullMonthTemperatures[sortedList[sortedList.Count /2]]) / 2.0f; 
            }
            else
            {
                value = FullMonthTemperatures[sortedList[sortedList.Count / 2 ]];
            }
            Console.WriteLine($"Median temperature: {value:f2}°C");
        }


        public void ChronologicalOrder()
        {
            List<int> CopyTemperature = new List<int>(FullMonthTemperatures);
            CopyTemperature.Sort();

            for (int i = 0; i < CopyTemperature.Count; i++)
            {
                Console.WriteLine();
                Console.WriteLine($"{CopyTemperature[i]}°C");
            }
        }

        //We can use this method if it is easier to understand. 
        /*private List<int> SortTemperatures() //Creates a sorted list of temperatures and returns that list if called. 
        {
            List <int> sortedList = [];
            sortedList.Insert(0, FullMonthTemperatures[0]);
            
            for (int i = 1; i < FullMonthTemperatures.Count; i++)
            {
                for (int j = 0; j < sortedList.Count; j++)
                {
                    if (FullMonthTemperatures[i] <= sortedList[j])
                    {
                        sortedList.Insert(j, FullMonthTemperatures[i]);
                        break; 
                    }
                    else if (j == sortedList.Count - 1)
                    {
                        sortedList.Insert(j + 1, FullMonthTemperatures[i]);
                        break; 
                    }
                }
            }
            return sortedList;
        }*/

        private List<int> SortTemperatures2() //Creates and returns a list of indices sorted by temperature in ascending order.
        {
            List <int> sortedList = [];
            sortedList.Insert(0, 0);
            
            for (int i = 1; i < FullMonthTemperatures.Count; i++)
            {
                for (int j = 0; j < sortedList.Count; j++)
                {
                    if (FullMonthTemperatures[i] <= FullMonthTemperatures[sortedList[j]])
                    {
                        sortedList.Insert(j, i);
                        break; 
                    }
                    else if (j == sortedList.Count - 1) 
                    {
                        sortedList.Insert(j + 1, i);
                        break; 
                    }
                }
            }
            return sortedList;
        }

        //public void UserStorySix(bool ascending) //Alternative method for user story six. 
        //{
        //    List <int> sortedList = SortTemperatures2();

        //    if (ascending)
        //    {
        //        for (int i = 0; i < sortedList.Count; i++)
        //        {
        //            DisplayDay(sortedList[i]);
        //        }
        //    }
        //    else
        //    {
        //        for (int i = sortedList.Count - 1; i >= 0; i--)
        //        {
        //            DisplayDay(sortedList[i]);
        //        }
        //    }
            
        //}

        //public void UserStorySeven(int threshold) //Alternative method for user story seven. 
        //{
        //    bool valueFound =  false;
        //    for (int i = 0; i < FullMonthTemperatures.Count; i++)
        //    {
        //        if (FullMonthTemperatures[i] > threshold)
        //        {
        //            DisplayDay(i);
        //            valueFound = true;
        //        }
        //    }
        //    if (!valueFound)
        //    {
        //        Console.WriteLine("No temperature above threshold found");
        //    }
        //}



        public void ExceedingValue(int temperatureLimit)
        {
            int valueFoundCounter = 0;


            for (int i = 0; i < FullMonthTemperatures.Count; i++)
            {

                int date_within_given_limit = 0;
                string date_within_given_limit_String;


                if (temperatureLimit < 0 && temperatureLimit > FullMonthTemperatures[i])
                {
                    date_within_given_limit = i + 1; // + 1 because index starts at 0

                    if ((date_within_given_limit - 1) < -10) // -1 because we increased its value by 1 before and just wants its value to be -1 in this specific calculation
                    {
                        valueFoundCounter++;
                        date_within_given_limit_String = ($"{date_within_given_limit:D2}");
                        Console.WriteLine($"Temperature: {FullMonthTemperatures[i]} Weekday: {FullMonthWeekdays[i]} Date: {date_within_given_limit_String + 1}/05-2026");
                    }

                    else if (date_within_given_limit > -9)
                    {
                        valueFoundCounter++;
                        Console.WriteLine($"Temperature: {FullMonthTemperatures[i]} Weekday: {FullMonthWeekdays[i]} Date: {date_within_given_limit + 1}/05-2026");
                    }
                    
                }



                else if (temperatureLimit > 0 && temperatureLimit < FullMonthTemperatures[i])
                {
                    date_within_given_limit = i + 1;

                    if ((date_within_given_limit - 1) < 10) // -1 because we increased its value by 1 before and just wants its value to be -1 in this specific calculation
                    {
                        valueFoundCounter++;
                        date_within_given_limit_String = ($"{date_within_given_limit:D2}");
                        Console.WriteLine($"Temperature: {FullMonthTemperatures[i]} Weekday: {FullMonthWeekdays[i]} Date: {date_within_given_limit_String}/05-2026");
                    }

                    else if (date_within_given_limit > 9)
                    {
                        valueFoundCounter++;
                        Console.WriteLine($"Temperature: {FullMonthTemperatures[i]} Weekday: {FullMonthWeekdays[i]} Date: {date_within_given_limit}/05-2026");
                    }
                }
            }


            if (valueFoundCounter == 0)
            {
                Console.WriteLine("Nothing was found within those limits");
            }
        }
        


  

        public void DisplayTemperaturesAroundDay()
        {
            Console.WriteLine("Enter a day in May (1–31) to display the temperatures for that day, " +
                              "the previous day, and the following day.");
            int day;
            //Denna loop är endast för att kontrollera input och be användaren att försöka igen om input != 1-31.
            while (true)  
            {
                if (int.TryParse(Console.ReadLine(), out day) && day is > 0 and < 32)
                {
                    break; 
                }
                Console.WriteLine("Please enter a number between 1 and 31");
            }
            int index = day - 1; //Hade kunnat använda "day" bara men skapar denna för att lättare ha koll på index. 
            if (day > 1) //Är day = 1 vill vi inte anropa metoden för att skriva ut värden, kontrollerar det här. 
            {
                DisplayDay(index - 1); //Anropar metod för att skriva ut värden för dagen innan. 
            }
            else
            {
                Console.WriteLine("There is no previous day in May");
            }
            
            DisplayDay(index); //Anropar metod för att skriva ut värden för dagen som användaren angav. 
            
            if (day < 31) //Är day = 31 vill vi inte anropa metoden för att skriva ut värden, kontrollerar det här. 
            {
                DisplayDay(index +1); //Anropar metod för att skriva ut värden för dagen efter. 
            }
            else
            {
                Console.WriteLine("There is no following day in May");
            }
        }

        private void DisplayDay(int index) //Denna metod är bara till för att skriva ut värden för metod 8.  
        {
            //Skapar dessa variabler för att WriteLine raden ska bli kortare. 
            int temperature = FullMonthTemperatures[index];
            string weekday = FullMonthWeekdays[index];
            
            Console.WriteLine($"Date: {index + 1}/05-2026, Temperature: {temperature}°C Weekday: {weekday}");
        }

        public void DisplayMostCommonTemperatures()
        {
            //Skapar en tom lista som kan spara ner temperatur värden när vi matchar en temperatur med en annan. 
            List<int> mostCommonTemp = [];
            int highestCount = 0; //Denna variabel sparar ner hur många gånger den inre for loopen matchar värden. 
            
            //2st loopar som går igenom listan "fullmonthTemperatures". Den inre loopen jämför värden 961 gånger. 
            for (int i = 0; i < FullMonthTemperatures.Count; i++) 
            {
                int currentTemperature = FullMonthTemperatures[i];
                int tempMatch = 0;
                /*Här sätter vi värdet på variabeln currentTemperature till värdet i "fullmonthTemperatures[i]".
                Därefter kontrollerar vi om detta värdet finns på flera ställen i listan "fullmonthTemperatures".*/
                for (int j = 0; j < FullMonthTemperatures.Count; j++)
                {
                    if (currentTemperature == FullMonthTemperatures[j])
                    {
                        tempMatch++;
                    }
                }
                //Uppdaterar highestCount variabeln med antal matchningar den inre loopen hittade. 
                if (tempMatch > highestCount) 
                {
                    highestCount = tempMatch;
                    
                    /*Rensar listan om den inre loopen lyckade matcha flera värden än vad den hade gjort innan.
                    Hittar vi ett nytt högsta värde spelar tidigare värden ingen roll.*/
                    mostCommonTemp.Clear(); 
                }
                //Lägger bara till temperatur värdet i listan om det inte redan finns ett likadant värde där. 
                if (tempMatch == highestCount && !mostCommonTemp.Contains(currentTemperature))
                {
                    mostCommonTemp.Add(currentTemperature);
                }
            }

            if (highestCount == 1) //Är högsta värdet 1 finns det inga matchade värden. 
            {
                Console.WriteLine("No temperature occurred more than once in May"); 
            }
            //Är highestCount > 1 men bara ett värde finns i listan skriver vi ut det här. 
            else if (mostCommonTemp.Count == 1)
            {
                Console.WriteLine($"The most common temperature in May was {mostCommonTemp[0]}°C, " +
                                  $"and it occurred {highestCount} times"); 
            }
            //Är highestCount > 1 och det finns flera värden i listan skriver vi ut dem här. 
            else if (mostCommonTemp.Count > 1)
            {
                string temperatures = string.Join("°C, ", mostCommonTemp) + "°C";
                
                Console.WriteLine($"The most common temperatures in May were {temperatures}, " +
                                  $"each occurring {highestCount} times.");
            }
        }



        public void RandomTemps_Generator()
        {
            Random randomNum = new Random();

            for (int i = 0; i < 31; i++)
            {
                FullMonthTemperatures.Add(randomNum.Next(-34, 35));
            }
        }


        


        public override string ToString()
        {
            return ($"{FullMonthTemperatures}");
        }


    }
}
