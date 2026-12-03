using System;

class Program
{
    static void Main(string[] args)
    {
        ActivityLog log = new ActivityLog("activity_log.txt");
        log.Load();

        string choice = "";

        while (choice != "5")
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. View activity log");
            Console.WriteLine("  5. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

            Activity activity = null;

            if (choice == "1")
            {
                activity = new BreathingActivity();
            }
            else if (choice == "2")
            {
                activity = new ReflectionActivity();
            }
            else if (choice == "3")
            {
                activity = new ListingActivity();
            }
            else if (choice == "4")
            {
                log.Display();
                Console.Write("\nPress Enter to return to the menu.");
                Console.ReadLine();
            }

            if (activity != null)
            {
                activity.Start();
                log.Record(activity.GetName(), activity.GetDuration());
            }
        }

        Console.Clear();
        Console.WriteLine("Goodbye, and take care!");
    }
}