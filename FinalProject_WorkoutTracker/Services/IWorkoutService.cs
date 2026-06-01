using FinalProject_WorkoutTracker.Models;

namespace FinalProject_WorkoutTracker.Services;

interface IWorkoutService
{
    void AddWorkout(Workout workout);
    void MarkCompleted(int id);
    void DeleteWorkout(int id);
    List<Workout> GetAll();
    int GetTotalDuration();
}
