Console.WriteLine("Lab 05 - Average From List");

List<decimal> grades = new List<decimal>();
grades.Add(4.5m);
grades.Add(3.0m);
grades.Add(5.0m);
grades.Add(4.0m);

decimal sum = 0;

// foreach visits every item in the list.
foreach (decimal grade in grades)
{
    sum = sum + grade;
}

decimal average = sum / grades.Count;

Console.WriteLine($"Average grade: {average:F1}");
