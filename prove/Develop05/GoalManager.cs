using System.IO;

// Owns the list of goals and the player's score, and runs the menu.
public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    // Creativity: every 1000 points is a new level with its own title.
    private int _pointsPerLevel = 1000;
    private string[] _rankTitles =
    {
        "Humble Seeker",
        "Faithful Steward",
        "Valiant Pilgrim",
        "Stalwart Defender",
        "Covenant Keeper",
        "Mighty Disciple",
        "Eternal Champion"
    };

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        string choice = "";

        while (choice != "6")
        {
            Console.WriteLine();
            DisplayPlayerInfo();
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine() ?? "6";

            switch (choice)
            {
                case "1":
                    CreateGoal();
                    break;
                case "2":
                    ListGoalDetails();
                    break;
                case "3":
                    SaveGoals();
                    break;
                case "4":
                    LoadGoals();
                    break;
                case "5":
                    RecordEvent();
                    break;
                case "6":
                    Console.WriteLine("Keep going on your Eternal Quest!");
                    break;
                default:
                    Console.WriteLine("Please choose a number from 1 to 6.");
                    break;
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        int level = GetLevel(_score);
        int toNext = _pointsPerLevel - (Math.Max(_score, 0) % _pointsPerLevel);
        Console.WriteLine($"You have {_score} points.");
        Console.WriteLine($"Level {level}: {GetRankTitle(level)} ({toNext} points to the next level)");
    }

    public void ListGoalNames()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_goals[i].GetShortName()}");
        }
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You don't have any goals yet.");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            // Polymorphism: each goal type builds its own details string.
            Console.WriteLine($"  {i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Negative Goal (a bad habit that costs points)");
        Console.Write("Which type of goal would you like to create? ");
        string type = Console.ReadLine() ?? "";

        if (type != "1" && type != "2" && type != "3" && type != "4")
        {
            Console.WriteLine("That isn't a goal type.");
            return;
        }

        string name = AskText("What is the name of your goal? ");
        string description = AskText("What is a short description of it? ");
        int points = AskNumber(type == "4"
            ? "How many points should you lose each time? "
            : "What is the amount of points associated with this goal? ");

        switch (type)
        {
            case "1":
                _goals.Add(new SimpleGoal(name, description, points));
                break;
            case "2":
                _goals.Add(new EternalGoal(name, description, points));
                break;
            case "3":
                int target = AskNumber("How many times does this goal need to be accomplished for a bonus? ");
                int bonus = AskNumber("What is the bonus for accomplishing it that many times? ");
                _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
                break;
            case "4":
                _goals.Add(new NegativeGoal(name, description, points));
                break;
        }
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You don't have any goals to record yet.");
            return;
        }

        Console.WriteLine("The goals are:");
        ListGoalNames();
        int index = AskNumber("Which goal did you accomplish? ") - 1;

        if (index < 0 || index >= _goals.Count)
        {
            Console.WriteLine("That isn't one of your goals.");
            return;
        }

        int oldLevel = GetLevel(_score);

        // Polymorphism: each goal type decides how many points it is worth.
        int earned = _goals[index].RecordEvent();
        _score += earned;

        if (earned > 0)
        {
            Console.WriteLine($"Congratulations! You have earned {earned} points!");
        }
        else if (earned < 0)
        {
            Console.WriteLine($"You lost {-earned} points.");
        }
        Console.WriteLine($"You now have {_score} points.");

        int newLevel = GetLevel(_score);
        if (newLevel > oldLevel)
        {
            Console.WriteLine();
            Console.WriteLine("*********************************************");
            Console.WriteLine($"  LEVEL UP! You are now Level {newLevel}:");
            Console.WriteLine($"  {GetRankTitle(newLevel)}");
            Console.WriteLine("*********************************************");
        }
    }

    public void SaveGoals()
    {
        string filename = AskText("What is the filename for the goal file? ");

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            // First line is the score; each line after that is one goal.
            outputFile.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine($"Saved {_goals.Count} goal(s) to {filename}.");
    }

    public void LoadGoals()
    {
        string filename = AskText("What is the filename for the goal file? ");

        if (!File.Exists(filename))
        {
            Console.WriteLine("That file doesn't exist.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);

        try
        {
            List<Goal> loadedGoals = new List<Goal>();
            int loadedScore = int.Parse(lines[0]);

            for (int i = 1; i < lines.Length; i++)
            {
                if (lines[i].Trim() == "")
                {
                    continue;
                }
                loadedGoals.Add(CreateGoalFromLine(lines[i]));
            }

            // Only replace the current goals once the whole file loaded correctly.
            _goals = loadedGoals;
            _score = loadedScore;
            Console.WriteLine($"Loaded {_goals.Count} goal(s) from {filename}.");
        }
        catch (Exception)
        {
            Console.WriteLine("That file isn't a valid goal file, so nothing was loaded.");
        }
    }

    // Factory Pattern: turns one saved line back into the right kind of goal.
    private Goal CreateGoalFromLine(string line)
    {
        string[] typeAndData = line.Split(":", 2);
        string type = typeAndData[0];
        string[] parts = typeAndData[1].Split("|");

        string name = parts[0];
        string description = parts[1];
        int points = int.Parse(parts[2]);

        switch (type)
        {
            case "SimpleGoal":
                return new SimpleGoal(name, description, points, bool.Parse(parts[3]));
            case "EternalGoal":
                return new EternalGoal(name, description, points);
            case "ChecklistGoal":
                return new ChecklistGoal(name, description, points,
                    int.Parse(parts[3]), int.Parse(parts[4]), int.Parse(parts[5]));
            case "NegativeGoal":
                return new NegativeGoal(name, description, points, int.Parse(parts[3]));
            default:
                throw new Exception($"Unknown goal type: {type}");
        }
    }

    private int GetLevel(int score)
    {
        return Math.Max(score, 0) / _pointsPerLevel + 1;
    }

    private string GetRankTitle(int level)
    {
        int index = Math.Min(level - 1, _rankTitles.Length - 1);
        return _rankTitles[index];
    }

    // Keeps asking until the user types something. Removes "|" and ":" because
    // those characters separate the fields in the save file.
    private string AskText(string prompt)
    {
        string answer = "";
        while (answer.Trim() == "")
        {
            Console.Write(prompt);
            answer = Console.ReadLine() ?? "";
        }
        return answer.Replace("|", "/").Replace(":", "-").Trim();
    }

    // Keeps asking until the user types a whole number.
    private int AskNumber(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int number))
            {
                return number;
            }
            Console.WriteLine("Please enter a whole number.");
        }
    }
}