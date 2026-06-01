using FinalProject_WorkoutTracker.Models;
using FinalProject_WorkoutTracker.Services;

// Interface-based service usage. Program depends on IWorkoutService.
IWorkoutService workoutService = new WorkoutService();

bool isRunning = true;

while (isRunning)
{
    Console.WriteLine();
    Console.WriteLine("Workout Tracker");
    Console.WriteLine("1. Add strength workout");
    Console.WriteLine("2. Add cardio workout");
    Console.WriteLine("3. Show all workouts");
    Console.WriteLine("4. Mark workout as completed");
    Console.WriteLine("5. Delete workout");
    Console.WriteLine("6. Show total duration");
    Console.WriteLine("7. Exit");
    Console.Write("Choose option: ");

    string choice = Console.ReadLine() ?? "";

    switch (choice)
    {
        case "1":
            AddStrengthWorkout(workoutService);
            break;
        case "2":
            AddCardioWorkout(workoutService);
            break;
        case "3":
            ShowAllWorkouts(workoutService);
            break;
        case "4":
            MarkWorkoutAsCompleted(workoutService);
            break;
        case "5":
            DeleteWorkout(workoutService);
            break;
        case "6":
            Console.WriteLine($"Total duration: {workoutService.GetTotalDuration()} minutes");
            break;
        case "7":
            isRunning = false;
            break;
        default:
            Console.WriteLine("Wrong option. Please choose 1-7.");
            break;
    }
}

static void AddStrengthWorkout(IWorkoutService workoutService)
{
    Console.Write("Enter workout name: ");
    string name = Console.ReadLine() ?? "";

    int duration = ReadInt("Enter duration in minutes: ");

    Console.Write("Enter muscle group: ");
    string muscleGroup = Console.ReadLine() ?? "";

    StrengthWorkout workout = new StrengthWorkout(name, duration, muscleGroup);
    workoutService.AddWorkout(workout);

    Console.WriteLine("Strength workout added.");
}

static void AddCardioWorkout(IWorkoutService workoutService)
{
    Console.Write("Enter workout name: ");
    string name = Console.ReadLine() ?? "";

    int duration = ReadInt("Enter duration in minutes: ");
    decimal distance = ReadDecimal("Enter distance in kilometers: ");

    CardioWorkout workout = new CardioWorkout(name, duration, distance);
    workoutService.AddWorkout(workout);

    Console.WriteLine("Cardio workout added.");
}

static void ShowAllWorkouts(IWorkoutService workoutService)
{
    List<Workout> workouts = workoutService.GetAll();

    if (workouts.Count == 0)
    {
        Console.WriteLine("No workouts yet.");
        return;
    }

    foreach (Workout workout in workouts)
    {
        // Polymorphism: each derived workout returns its own summary.
        Console.WriteLine(workout.GetSummary());
    }
}

static void MarkWorkoutAsCompleted(IWorkoutService workoutService)
{
    int id = ReadInt("Enter workout id to mark completed: ");
    workoutService.MarkCompleted(id);
    Console.WriteLine("Completed status updated if the id exists.");
}

static void DeleteWorkout(IWorkoutService workoutService)
{
    int id = ReadInt("Enter workout id to delete: ");
    workoutService.DeleteWorkout(id);
    Console.WriteLine("Workout deleted if the id exists.");
}

static int ReadInt(string message)
{
    while (true)
    {
        Console.Write(message);
        string input = Console.ReadLine() ?? "";

        if (int.TryParse(input, out int number))
        {
            return number;
        }

        Console.WriteLine("Please enter a valid whole number.");
    }
}

static decimal ReadDecimal(string message)
{
    while (true)
    {
        Console.Write(message);
        string input = Console.ReadLine() ?? "";

        if (decimal.TryParse(input, out decimal number))
        {
            return number;
        }

        Console.WriteLine("Please enter a valid decimal number.");
    }
}
