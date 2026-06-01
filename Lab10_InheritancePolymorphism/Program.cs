Console.WriteLine("Lab 10 - Inheritance Polymorphism");

List<Activity> activities = new List<Activity>();
activities.Add(new StudyActivity("C# practice", 60, "interfaces"));
activities.Add(new SportActivity("Running", 30, "park"));

// Polymorphism: the correct GetSummary method is called for each child class.
foreach (Activity activity in activities)
{
    Console.WriteLine(activity.GetSummary());
}

abstract class Activity
{
    public string Name { get; set; }
    public int DurationMinutes { get; set; }

    protected Activity(string name, int durationMinutes)
    {
        Name = name;
        DurationMinutes = durationMinutes;
    }

    public abstract string GetSummary();
}

class StudyActivity : Activity
{
    public string Topic { get; set; }

    public StudyActivity(string name, int durationMinutes, string topic)
        : base(name, durationMinutes)
    {
        Topic = topic;
    }

    public override string GetSummary()
    {
        return $"Study: {Name}, topic: {Topic}, duration: {DurationMinutes} minutes";
    }
}

class SportActivity : Activity
{
    public string Place { get; set; }

    public SportActivity(string name, int durationMinutes, string place)
        : base(name, durationMinutes)
    {
        Place = place;
    }

    public override string GetSummary()
    {
        return $"Sport: {Name}, place: {Place}, duration: {DurationMinutes} minutes";
    }
}
