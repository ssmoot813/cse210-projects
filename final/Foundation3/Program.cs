using System;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address("120 College Ave", "Rexburg", "ID", "USA");
        Lecture lecture = new Lecture("Beavers and Drought Recovery", "How beaver dams help bring dry streams back to life.", "January 14, 2027", "7:00 PM", address1, "Dr. Karen Whitfield", 150);

        Address address2 = new Address("455 River Rd", "Idaho Falls", "ID", "USA");
        Reception reception = new Reception("Carter Wedding Reception", "Dinner and dancing to celebrate the new couple.", "March 20, 2027", "6:00 PM", address2, "rsvp@example.com");

        Address address3 = new Address("80 Park Ln", "Driggs", "ID", "USA");
        OutdoorGathering gathering = new OutdoorGathering("Summer Star Party", "Bring a blanket and look through the telescopes.", "July 10, 2027", "9:30 PM", address3, "Clear skies with a low of 52 degrees");

        List<Event> events = new List<Event> { lecture, reception, gathering };

        int eventNumber = 1;
        foreach (Event currentEvent in events)
        {
            Console.WriteLine($"========== EVENT {eventNumber} ==========");
            Console.WriteLine("--- Standard Details ---");
            Console.WriteLine(currentEvent.GetStandardDetails());
            Console.WriteLine();
            Console.WriteLine("--- Full Details ---");
            Console.WriteLine(currentEvent.GetFullDetails());
            Console.WriteLine();
            Console.WriteLine("--- Short Description ---");
            Console.WriteLine(currentEvent.GetShortDescription());
            Console.WriteLine();
            eventNumber++;
        }
    }
}
