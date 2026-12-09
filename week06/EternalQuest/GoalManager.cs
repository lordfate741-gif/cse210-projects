using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score = 0;

    private const int PointsPerLevel = 1000;
    private string[] _levelTitles =
    {
        "Novice", "Apprentice", "Adventurer", "Champion", "Hero", "Legend"
    };

    public void Start()
    {
        string choice = "";

        while (choice != "6")
        {
            Console.WriteLine();
            DisplayPlayerInfo();
            Console.WriteLine("\nMenu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

            if (choice == "1")
            {
                CreateGoal();
            }
            else if (choice == "2")
            {
                ListGoalDetails();
            }
            else if (choice == "3")
            {
                SaveGoals();
            }
            else if (choice == "4")
            {
                LoadGoals();
            }
            else if (choice == "5")
            {
                RecordEvent();
            }
            else if (choice != "6")
            {
                Console.WriteLine("Please choose a number from 1 to 6.");
            }
        }

        Console.WriteLine("Keep going on your quest. Goodbye!");
    }

    // ----- Gamification: levels -----

    private int GetLevel()
    {
        return _score / PointsPerLevel + 1;
    }

    private string GetLevelTitle()
    {
        int index = Math.Min(GetLevel() - 1, _levelTitles.Length - 1);
        return _levelTitles[index];
    }

    private void DisplayPlayerInfo()
    {
        int intoLevel = _score % PointsPerLevel;
        int filled = intoLevel * 20 / PointsPerLevel;
        string bar = new string('#', filled) + new string('-', 20 - filled);

        Console.WriteLine($"You have {_score} points.");
        Console.WriteLine($"Level {GetLevel()}: {GetLevelTitle()}  [{bar}] {intoLevel}/{PointsPerLevel} to next level");
    }

    // ----- Menu actions -----

    private void CreateGoal()
    {
        Console.WriteLine("\nThe types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Negative Goal (a bad habit that costs points)");
        Console.Write("Which type of goal would you like to create? ");
        string type = Console.ReadLine();

        if (type != "1" && type != "2" && type != "3" && type != "4")
        {
            Console.WriteLine("That is not a goal type.");
            return;
        }

        string name = ReadText("What is the name of your goal? ");
        string description = ReadText("What is a short description of it? ");

        if (type == "1")
        {
            int points = ReadNumber("What is the amount of points associated with this goal? ");
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (type == "2")
        {
            int points = ReadNumber("What is the amount of points associated with this goal? ");
            _goals.Add(new EternalGoal(name, description, points));
        }
        else if (type == "3")
        {
            int points = ReadNumber("What is the amount of points associated with each time? ");
            int target = ReadNumber("How many times does this goal need to be accomplished for a bonus? ");
            int bonus = ReadNumber("What is the bonus for accomplishing it that many times? ");
            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
        }
        else
        {
            int points = ReadNumber("How many points does this bad habit cost each time? ");
            _goals.Add(new NegativeGoal(name, description, points));
        }

        Console.WriteLine("Goal created!");
    }

    private void ListGoalDetails()
    {
        Console.WriteLine("\nThe goals are:");

        if (_goals.Count == 0)
        {
            Console.WriteLine("  (no goals yet)");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    private void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("\nYou have no goals yet. Create one first.");
            return;
        }

        Console.WriteLine("\nThe goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetShortName()}");
        }

        int number = ReadNumber("Which goal did you accomplish? ");

        if (number < 1 || number > _goals.Count)
        {
            Console.WriteLine("That is not a goal on the list.");
            return;
        }

        Goal goal = _goals[number - 1];
        int levelBefore = GetLevel();

        int earned = goal.RecordEvent();

        if (earned == 0 && goal.IsComplete())
        {
            Console.WriteLine("That goal is already complete. No points awarded.");
            return;
        }

        _score = Math.Max(0, _score + earned);

        if (earned >= 0)
        {
            Console.WriteLine($"Congratulations! You have earned {earned} points!");
        }
        else
        {
            Console.WriteLine($"Oh no! You lost {-earned} points. Tomorrow is a new chance.");
        }

        if (goal.IsComplete())
        {
            Console.WriteLine($"*** You completed \"{goal.GetShortName()}\"! ***");
        }

        if (GetLevel() > levelBefore)
        {
            Console.WriteLine($"*** LEVEL UP! You are now Level {GetLevel()}: {GetLevelTitle()}! ***");
        }
    }

    // ----- Saving and loading -----

    private void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        using (StreamWriter writer = new StreamWriter(filename))
        {
            writer.WriteLine(_score);

            foreach (Goal goal in _goals)
            {
                writer.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine("Goals saved.");
    }

    private void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        if (!File.Exists(filename))
        {
            Console.WriteLine("That file was not found.");
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(filename);
            List<Goal> loaded = new List<Goal>();
            int score = int.Parse(lines[0]);

            for (int i = 1; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');
                string type = parts[0];
                string name = parts[1];
                string description = parts[2];
                int points = int.Parse(parts[3]);

                if (type == "SimpleGoal")
                {
                    loaded.Add(new SimpleGoal(name, description, points, bool.Parse(parts[4])));
                }
                else if (type == "EternalGoal")
                {
                    loaded.Add(new EternalGoal(name, description, points));
                }
                else if (type == "ChecklistGoal")
                {
                    int bonus = int.Parse(parts[4]);
                    int target = int.Parse(parts[5]);
                    int amount = int.Parse(parts[6]);
                    loaded.Add(new ChecklistGoal(name, description, points, target, bonus, amount));
                }
                else if (type == "NegativeGoal")
                {
                    loaded.Add(new NegativeGoal(name, description, points));
                }
            }

            _score = score;
            _goals = loaded;
            Console.WriteLine("Goals loaded.");
        }
        catch (Exception)
        {
            Console.WriteLine("That file could not be read. It may not be a goal file.");
        }
    }

    // ----- Input helpers -----

    private string ReadText(string prompt)
    {
        Console.Write(prompt);
        string text = Console.ReadLine();

        // The '|' character separates fields in the save file, so don't allow it.
        return text.Replace("|", "/");
    }

    private int ReadNumber(string prompt)
    {
        Console.Write(prompt);
        int number;

        while (!int.TryParse(Console.ReadLine(), out number) || number < 0)
        {
            Console.Write("Please enter a whole number (0 or more): ");
        }

        return number;
    }
}