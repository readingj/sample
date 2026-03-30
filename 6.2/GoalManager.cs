using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private float _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0f;
    }

    public void Run()
    {
        bool active = true;
        while (active)
        {
            Console.WriteLine("\n--- Eternal Quest ---");
            Console.WriteLine("1. Show Score");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Add Goal");
            Console.WriteLine("4. Record Progress");
            Console.WriteLine("5. Save Goals");
            Console.WriteLine("6. Load Goals");
            Console.WriteLine("7. Quit");
            Console.Write("Select option: ");

            string input = Console.ReadLine();
            switch (input)
            {
                case "1": ShowScore(); break;
                case "2": ListGoals(); break;
                case "3": AddGoal(); break;
                case "4": RecordProgress(); break;
                case "5": SaveGoals("goals.txt"); break;
                case "6": LoadGoals("goals.txt"); break;
                case "7": active = false; break;
                default: Console.WriteLine("Invalid choice."); break;
            }
        }
    }

    private void ShowScore()
    {
        int level = (int)(_score / 1000);
        Console.WriteLine($"Score: {_score:F2} | Level {level} {GetTitle(level)}");
    }

    private string GetTitle(int level)
    {
        if (level < 3) return "Apprentice";
        if (level < 6) return "Warrior";
        if (level < 10) return "Champion";
        return "Legend";
    }

    private void ListGoals()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals yet.");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].ShowDetails()}");
        }
    }

    private void AddGoal()
    {
        Console.WriteLine("Choose type: 1=Simple, 2=Eternal, 3=Checklist");
        string type = Console.ReadLine();

        Console.Write("Title: ");
        string title = Console.ReadLine();

        Console.Write("Description: ");
        string desc = Console.ReadLine();

        Console.Write("Points: ");
        float pts = float.Parse(Console.ReadLine());

        if (type == "1")
        {
            _goals.Add(new SimpleGoal(title, desc, pts));
        }
        else if (type == "2")
        {
            _goals.Add(new EternalGoal(title, desc, pts));
        }
        else if (type == "3")
        {
            Console.Write("Target count: ");
            int target = int.Parse(Console.ReadLine());

            Console.Write("Bonus: ");
            float bonus = float.Parse(Console.ReadLine());

            _goals.Add(new ChecklistGoal(title, desc, pts, target, bonus));
        }
    }

    private void RecordProgress()
    {
        ListGoals();
        Console.Write("Which goal number? ");
        int choice = int.Parse(Console.ReadLine()) - 1;

        if (choice >= 0 && choice < _goals.Count)
        {
            float earned = _goals[choice].RecordEvent();
            _score += earned;
            Console.WriteLine($"Progress recorded! Earned {earned:F2} points.");
        }
    }

    public void SaveGoals(string filename)
    {
        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);
            foreach (Goal g in _goals)
            {
                outputFile.WriteLine(g.SaveString());
            }
        }
        Console.WriteLine("Goals saved.");
    }

    public void LoadGoals(string filename)
    {
        if (!File.Exists(filename))
        {
            Console.WriteLine("No save file found.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);
        _goals.Clear();
        _score = float.Parse(lines[0]);

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split('|');
            string type = parts[0];

            if (type == "SimpleGoal") _goals.Add(SimpleGoal.Load(parts));
            else if (type == "EternalGoal") _goals.Add(EternalGoal.Load(parts));
            else if (type == "ChecklistGoal") _goals.Add(ChecklistGoal.Load(parts));
        }
        Console.WriteLine("Goals loaded.");
    }
}