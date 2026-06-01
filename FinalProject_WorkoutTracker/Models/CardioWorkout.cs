namespace FinalProject_WorkoutTracker.Models;

class CardioWorkout : Workout
{
    public decimal DistanceKm { get; set; }

    public CardioWorkout(string name, int durationMinutes, decimal distanceKm)
        : base(name, durationMinutes)
    {
        if (distanceKm < 0)
        {
            DistanceKm = 0;
        }
        else
        {
            DistanceKm = distanceKm;
        }
    }

    public override string GetSummary()
    {
        return $"{Id}. Cardio - {Name}, distance: {DistanceKm} km, duration: {DurationMinutes} minutes, completed: {IsCompleted}";
    }
}
