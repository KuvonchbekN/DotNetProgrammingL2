Console.WriteLine("Lab 04 - Add and Remove From List");

List<string> names = new List<string>();

// Add places new items into the list.
names.Add("Anna");
names.Add("Mark");
names.Add("Julia");

Console.WriteLine($"Count before remove: {names.Count}");

// Remove deletes the selected item from the list.
names.Remove("Mark");

Console.WriteLine($"Count after remove: {names.Count}");
Console.WriteLine("Remaining names:");

foreach (string name in names)
{
    Console.WriteLine(name);
}
