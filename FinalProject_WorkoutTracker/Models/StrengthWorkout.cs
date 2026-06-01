namespace FinalProject_WorkoutTracker.Models;

class StrengthWorkout : Workout
{
    public string MuscleGroup { get; set; }

    public StrengthWorkout(string name, int durationMinutes, string muscleGroup)
        : base(name, durationMinutes)
    {
        MuscleGroup = muscleGroup;
    }

    public override string GetSummary()
    {
        return $"{Id}. Strength - {Name}, muscle group: {MuscleGroup}, duration: {DurationMinutes} minutes, completed: {IsCompleted}";
    }
}
