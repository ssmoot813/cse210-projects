// Creativity: a bad habit to avoid. Recording it takes points away.
public class NegativeGoal : Goal
{
    private int _timesSlipped;

    public NegativeGoal(string shortName, string description, int points)
        : base(shortName, description, points)
    {
        _timesSlipped = 0;
    }

    // Used when loading from a file.
    public NegativeGoal(string shortName, string description, int points, int timesSlipped)
        : base(shortName, description, points)
    {
        _timesSlipped = timesSlipped;
    }

    public override int RecordEvent()
    {
        _timesSlipped++;
        Console.WriteLine("That one costs you. Tomorrow is a new day!");
        return -GetPoints();
    }

    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        return $"[-] {GetShortName()} ({GetDescription()}) -- Avoid this! Slipped {_timesSlipped} time(s)";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal:{GetBaseData()}|{_timesSlipped}";
    }
}