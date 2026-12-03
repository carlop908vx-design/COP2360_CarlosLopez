using System;
using System.Collections.Generic;

namespace ContractorProject
{
    class Program
    {
        static void Main(string[] args)
        {
            // A list to hold all the subcontractors the user creates
            List<Subcontractor> subcontractors = new List<Subcontractor>();

            string answer = "y";

            while (answer == "y")
            {
                Console.WriteLine();
                Console.WriteLine("Enter the subcontractor's information.");

                Console.Write("Name: ");
                string name = Console.ReadLine();

                Console.Write("Contractor number: ");
                int number;
                while (!int.TryParse(Console.ReadLine(), out number))
                {
                    Console.Write("Please enter a whole number: ");
                }

                Console.Write("Start date (MM/DD/YYYY): ");
                DateTime startDate;
                while (!DateTime.TryParse(Console.ReadLine(), out startDate))
                {
                    Console.Write("Please enter a valid date (MM/DD/YYYY): ");
                }

                Console.Write("Shift (1 = Day, 2 = Night): ");
                int shift;
                while (!int.TryParse(Console.ReadLine(), out shift) || (shift != 1 && shift != 2))
                {
                    Console.Write("Please enter 1 or 2: ");
                }

                Console.Write("Hourly pay rate: ");
                double rate;
                while (!double.TryParse(Console.ReadLine(), out rate) || rate < 0)
                {
                    Console.Write("Please enter a valid pay rate: ");
                }

                Console.Write("Hours worked: ");
                double hours;
                while (!double.TryParse(Console.ReadLine(), out hours) || hours < 0)
                {
                    Console.Write("Please enter a valid number of hours: ");
                }

                // Create the object and add it to the list
                Subcontractor sub = new Subcontractor(name, number, startDate, shift, rate);
                subcontractors.Add(sub);

                // Show the pay for this subcontractor
                float pay = sub.ComputePay(hours);
                Console.WriteLine(sub.Name + " earned " + pay.ToString("C"));

                Console.Write("Add another subcontractor? (y/n): ");
                answer = Console.ReadLine().ToLower();
            }

            // Show everyone that was entered
            Console.WriteLine();
            Console.WriteLine("All subcontractors:");
            foreach (Subcontractor s in subcontractors)
            {
                // Turn the shift number into words
                string shiftName;
                if (s.Shift == 1)
                {
                    shiftName = "Day Shift";
                }
                else
                {
                    shiftName = "Night Shift";
                }

                Console.WriteLine(s.Name + "  #" + s.Number +
                                  "  Started: " + s.StartDate.ToShortDateString() +
                                  "  Shift: " + shiftName +
                                  "  Rate: " + s.HourlyPayRate.ToString("C"));
            }

            Console.WriteLine();
            Console.WriteLine("Press Enter to exit.");
            Console.ReadLine();
        }
    }
}