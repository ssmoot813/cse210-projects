public class Event
{
    private string _title;
    private string _description;
    private string _date;
    private string _time;
    private Address _address;
    private string _eventType;

    public Event(string title, string description, string date, string time, Address address, string eventType)
    {
        _title = title;
        _description = description;
        _date = date;
        _time = time;
        _address = address;
        _eventType = eventType;
    }

    public string GetStandardDetails()
    {
        return $"{_title}\n{_description}\nDate: {_date}\nTime: {_time}\nAddress: {_address.GetFullAddress()}";
    }

    // Each type of event adds its own information to this
    public virtual string GetFullDetails()
    {
        return $"{GetStandardDetails()}\nEvent Type: {_eventType}";
    }

    public string GetShortDescription()
    {
        return $"{_eventType}: {_title} - {_date}";
    }
}
