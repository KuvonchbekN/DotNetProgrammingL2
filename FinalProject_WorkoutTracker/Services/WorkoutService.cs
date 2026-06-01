using FinalProject_WorkoutTracker.Models;

namespace FinalProject_WorkoutTracker.Services;

class WorkoutService : IWorkoutService
{
    private readonly List<Workout> _workouts = new List<Workout>();
    private int _nextId = 1;

    public void AddWorkout(Workout workout)
    {
        workout.Id = _nextId;
        _workouts.Add(workout);
        _nextId++;
    }

    public void MarkCompleted(int id)
    {
        foreach (Workout workout in _workouts)
        {
            if (workout.Id == id)
            {
                workout.IsCompleted = true;
            }
        }
    }

    public void DeleteWorkout(int id)
    {
        Workout? workoutToDelete = null;

        foreach (Workout workout in _workouts)
        {
            if (workout.Id == id)
            {
                workoutToDelete = workout;
            }
        }

        if (workoutToDelete != null)
        {
            _workouts.Remove(workoutToDelete);
        }
    }

    public List<Workout> GetAll()
    {
        return _workouts;
    }

    public int GetTotalDuration()
    {
        int total = 0;

        foreach (Workout workout in _workouts)
        {
            total = total + workout.DurationMinutes;
        }

        return total;
    }
}
