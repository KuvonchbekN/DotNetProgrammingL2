Console.WriteLine("Lab 08 - List Of Person");

List<Person> people = new List<Person>();

people.Add(new Person { Name = "Anna", Grade = 5 });
people.Add(new Person { Name = "Mark", Grade = 4 });
people.Add(new Person { Name = "Julia", Grade = 3 });

int sum = 0;

foreach (Person person in people)
{
    Console.WriteLine($"{person.Name}: {person.Grade}");
    sum = sum + person.Grade;
}

decimal average = (decimal)sum / people.Count;
Console.WriteLine($"Average grade: {average:F1}");

class Person
{
    public string Name { get; set; } = "";
    public int Grade { get; set; }
}
