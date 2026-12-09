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
                Console.WriteLine("1. Create Task");
                Console.WriteLine("2. Update Task Status");
                Console.WriteLine("4. Sort Tasks by Deadline");
                Console.WriteLine("5. Sort Tasks by Priority");
                Console.WriteLine("6. Export Report");
                Console.WriteLine("3. Search Task");
                Console.WriteLine("4. View All Tasks");
                Console.WriteLine("8. View Activity Logs");
                Console.WriteLine("5. Exit");
                Console.WriteLine("================================");

                Console.Write("Enter your Choice: ");
                string choice = Console.ReadLine();

                Console.Clear();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Create New Task feature coming soon...");
                        break;

                    case "2":
                        Console.WriteLine("Update Task Status feature coming soon...");
                        break;

                    case "3":
                        Console.WriteLine("Search Task feature coming soon...");
                        break;

                    case "4":
                        Console.WriteLine("Sort By Deadline feature coming soon...");
                        break;

                    case "5":
                        Console.WriteLine("Sort By Priority feature coming soon...");
                        break;

                    case "6":
                        Console.WriteLine("Export Report feature coming soon...");
                        break;

                    case "7":
                        Console.WriteLine("View All Tasks feature coming soon...");
                        break;

                    case "8":
                        Console.WriteLine("View Activity Logs feature coming soon...");
                        break;

                    case "9":
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Thank you for using Task Tracker!");
                        Console.ResetColor();
                        running = false;
                        break;

                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice. Please enter 1-9.");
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
