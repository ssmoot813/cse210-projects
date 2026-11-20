// Base class for every kind of goal. Holds the shared data and defines
// the behaviors each derived goal must provide.
public abstract class Goal
{
    private string _shortName;
    private string _description;
    private int _points;

    public Goal(string shortName, string description, int points)
    {
        _shortName = shortName;
        _description = description;
        _points = points;
    }

    public string GetShortName()
    {
        return _shortName;
    }

    public string GetDescription()
    {
        return _description;
    }

    public int GetPoints()
    {
        return _points;
    }

    // Records one event for this goal and returns the points earned (can be negative).
    public abstract int RecordEvent();

    public abstract bool IsComplete();

    // Text used when listing goals, e.g. "[ ] Run (Run 3 miles)".
    public virtual string GetDetailsString()
    {
        string checkbox = IsComplete() ? "[X]" : "[ ]";
        return $"{checkbox} {_shortName} ({_description})";
    }

    // One line of text used to save this goal to a file.
    public abstract string GetStringRepresentation();

    // Shared helper so every goal saves its name, description and points the same way.
    protected string GetBaseData()
    {
        return $"{_shortName}|{_description}|{_points}";
    }
}