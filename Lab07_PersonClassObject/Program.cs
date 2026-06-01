Console.WriteLine("Lab 07 - Person Class Object");

// This creates one object from the Person class.
Person person = new Person();
person.Name = "Anna";
person.Grade = 5;

Console.WriteLine($"Name: {person.Name}");
Console.WriteLine($"Grade: {person.Grade}");

class Person
{
    public string Name { get; set; } = "";
    public int Grade { get; set; }
}
