public class Activity
{
    private DateTime _date;
    private int _minutes;
    private string _activityName;

    public Activity(DateTime date, int minutes, string activityName)
    {
        _date = date;
        _minutes = minutes;
        _activityName = activityName;
    }

    public int GetMinutes()
    {
        return _minutes;
    }

    // Each activity overrides these three with its own math
    public virtual double GetDistance()
    {
        return 0;
    }

    public virtual double GetSpeed()
    {
        return 0;
    }

    public virtual double GetPace()
    {
        return 0;
    }

    public string GetSummary()
    {
        return $"{_date:dd MMM yyyy} {_activityName} ({_minutes} min): Distance {GetDistance():0.0} miles, Speed {GetSpeed():0.0} mph, Pace: {GetPace():0.0} min per mile";
    }
}
