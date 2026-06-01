Console.WriteLine("Lab 09 - Class Constructor Method");

Student firstStudent = new Student("Anna", 5);
Student secondStudent = new Student("Mark", 2);

Console.WriteLine(firstStudent.GetDescription());
Console.WriteLine($"Passed: {firstStudent.IsPassed()}");

Console.WriteLine(secondStudent.GetDescription());
Console.WriteLine($"Passed: {secondStudent.IsPassed()}");

class Student
{
    public string Name { get; set; }
    public int Grade { get; set; }

    // Constructor sets the first values when the object is created.
    public Student(string name, int grade)
    {
        Name = name;
        Grade = grade;
    }

    public string GetDescription()
    {
        return $"{Name} has grade {Grade}";
    }

    public bool IsPassed()
    {
        return Grade >= 3;
    }
}
