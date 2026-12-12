using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Tracker_App
{
    internal class TaskNova
    {
        static void Main(string[] args)
        {
            Console.Title = "Task & Project Tracker System";

            

            bool running = true;

            while (running)
            {
                Console.Clear();


                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("================================");
                Console.WriteLine("   TASK & PROJECT TRACKER");
                Console.WriteLine("================================");
                Console.ResetColor();
                Console.WriteLine("1. Create New Task");
                Console.WriteLine("2. Update Task Status");
                Console.WriteLine("3. Search Tasks by ID");
                Console.WriteLine("4. Sort Tasks by Deadline");
                Console.WriteLine("5. Export Report");
                Console.WriteLine("6. View All Tasks");
                Console.WriteLine("7. Exit");
                Console.WriteLine("================================");

                Console.Write("Enter your Choice: ");
                string choice = Console.ReadLine();

                Console.Clear();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Create New Task");
                        break;

                    case "2":
                        Console.WriteLine("Update Task Status");
                        break;

                    case "3":
                        Console.WriteLine("Search Task by ID.");
                        break;

                    case "4":
                        Console.WriteLine("Sort Tasks (Deadline or Priority)");
                        break;

                    case "5":
                        Console.WriteLine("Export Report");
                        break;

                    case "6":
                        Console.WriteLine("View All Tasks");
                        break;

               
                    case "7":
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Thank you for using Task Tracker!");
                        Console.ResetColor();
                        running = false;
                        break;

                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice. Please enter 1-7.");
                        Console.ResetColor();
                        break;
                }

                if (running)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }
            }

        }
           
    }
}
