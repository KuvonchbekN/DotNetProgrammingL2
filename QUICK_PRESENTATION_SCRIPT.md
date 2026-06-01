# Quick Presentation Script

Hello, this is my final project called Workout Tracker. It is a simple console application written in C# and .NET.

The main idea is that the user can add workouts, show all workouts, mark a workout as completed, delete a workout, and show the total training duration.

## Concepts

**Class:** A class is a template for objects. In my project, `Workout`, `StrengthWorkout`, `CardioWorkout`, and `WorkoutService` are classes.

**Object:** An object is a real instance of a class. For example, when I create `new StrengthWorkout(...)`, I create one workout object.

**Constructor:** A constructor sets initial values when an object is created. In `StrengthWorkout` and `CardioWorkout`, the constructor receives the workout name and duration.

**Encapsulation:** Encapsulation means keeping data controlled inside a class. In `Workout`, the fields for name and duration are private, and the properties validate the values.

**Inheritance:** Inheritance means one class can reuse another class. `StrengthWorkout` and `CardioWorkout` inherit from the abstract base class `Workout`.

**Polymorphism:** Polymorphism means different child classes can have different versions of the same method. Both workout types override `GetSummary()`, and the program calls it through a `Workout` variable.

**Interface:** An interface describes what methods a service must have. `IWorkoutService` defines methods such as `AddWorkout`, `DeleteWorkout`, and `GetAll`.

**Dependency injection / interface usage:** In `Program.cs`, I use `IWorkoutService workoutService = new WorkoutService();`. This means the program depends on the interface, not directly on the implementation.

**List<T>:** The service stores workouts in `List<Workout>`. This lets the program keep many workout objects in memory.

**while loop:** The menu uses a `while` loop so the program keeps running until the user chooses Exit.

**if/switch:** The program uses `switch` for menu choices and `if` for input validation and empty list checks.

This project is intentionally simple, but it demonstrates the main object-oriented programming concepts from the laboratory classes.
