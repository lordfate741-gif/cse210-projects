using System;
using System.Collections.Generic;

public class ListingActivity : Activity
{
    private NoRepeatPicker _prompts = new NoRepeatPicker(new List<string>
    {
        "Who are people that you appreciate?",
        "What are personal strengths of yours?",
        "Who are people that you have helped this week?",
        "What moments this month have brought you peace?",
        "Who are some of your personal heroes?"
    });

    public ListingActivity() : base(
        "Listing Activity",
        "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.")
    {
    }

    protected override void Run()
    {
        Console.WriteLine("List as many responses as you can to the following prompt:\n");
        Console.WriteLine($"--- {_prompts.GetNext()} ---\n");
        Console.Write("You may begin in: ");
        ShowCountDown(5);
        Console.WriteLine("\n");

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());
        List<string> items = new List<string>();

        while (DateTime.Now < endTime)
        {
            Console.Write("> ");
            string item = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(item))
            {
                items.Add(item);
            }
        }

        Console.WriteLine($"\nYou listed {items.Count} items!");
    }
}