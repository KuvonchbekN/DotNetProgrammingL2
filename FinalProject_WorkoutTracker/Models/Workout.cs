namespace FinalProject_WorkoutTracker.Models;

abstract class Workout
{
    private string _name;
    private int _durationMinutes;

    public int Id { get; set; }
    public bool IsCompleted { get; set; }

    public string Name
    {
        get
        {
            return _name;
        }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                _name = "Unknown workout";
            }
            else
            {
                _name = value;
            }
        }
    }

    public int DurationMinutes
    {
        get
        {
            return _durationMinutes;
        }
        set
        {
            if (value < 1)
            {
                _durationMinutes = 1;
            }
            else
            {
                _durationMinutes = value;
            }
        }
    }

    // Constructor sets common workout data.
    protected Workout(string name, int durationMinutes)
    {
        _name = "";
        Name = name;
        DurationMinutes = durationMinutes;
        IsCompleted = false;
    }

    public abstract string GetSummary();
}
