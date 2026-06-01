# DotNetProgrammingL2

Simple cross-platform C#/.NET console examples for ".NET Programming L2".

All examples use .NET 8 console projects and run on macOS, Windows, and Linux. There is no database, web API, Windows Forms, or external package.

## How to run

Go into any lab folder and run:

```bash
cd DotNetProgrammingL2/Lab01_BasicCalculation
dotnet run
```

For the final project:

```bash
cd DotNetProgrammingL2/FinalProject_WorkoutTracker
dotnet run
```

To build all projects from the root:

```bash
cd DotNetProgrammingL2
dotnet build
```

## Laboratory folders

| Folder | Demonstrates |
|---|---|
| Lab01_BasicCalculation | variables, console input, decimal parsing, arithmetic operators |
| Lab02_DivisionByZeroCondition | if condition, return, division by zero check |
| Lab03_GenericListDecimal | generic collection `List<decimal>`, Add, foreach |
| Lab04_AddRemoveFromList | `List<string>`, Add, Remove, Count, foreach |
| Lab05_AverageFromList | foreach loop, Count, decimal division, average calculation |
| Lab06_ObjectArrayAndCasting | `object[,]`, two-dimensional table, casting to string and int |
| Lab07_PersonClassObject | class, object, properties |
| Lab08_ListOfPerson | `List<Person>`, objects in a collection, foreach, average grade |
| Lab09_ClassConstructorMethod | constructor, methods, properties |
| Lab10_InheritancePolymorphism | abstract class, inheritance, override, polymorphism |
| Lab11_InterfaceService | interface, service class, private `List<T>`, interface-based usage |

## Final project

`FinalProject_WorkoutTracker` is a simple console application for tracking workouts.

It demonstrates:

- class and object
- constructor
- encapsulation with validation
- inheritance with an abstract `Workout` base class
- polymorphism through overridden `GetSummary()` methods
- interface `IWorkoutService`
- interface-based service usage with `IWorkoutService workoutService = new WorkoutService();`
- `List<Workout>`
- `while` loop for the menu
- `switch` and `if` statements for choices and validation

## Screenshot checklist

- Screenshot each `Program.cs` file.
- Screenshot terminal output after running each lab.
- For Lab02, use second number `0` to show the condition.
- For the final project, screenshot the folder structure, model classes, interface, service, menu, and sample running output.
- Use `SCREENSHOT_GUIDE.md` for the full checklist.
