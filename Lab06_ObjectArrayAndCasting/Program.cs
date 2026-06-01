Console.WriteLine("Lab 06 - Object Array And Casting");

// object[,] can store different data types in one table.
object[,] students = new object[3, 2];

students[0, 0] = "Anna";
students[0, 1] = 5;
students[1, 0] = "Mark";
students[1, 1] = 4;
students[2, 0] = "Julia";
students[2, 1] = 3;

for (int row = 0; row < 3; row++)
{
    // Cast object values back to their real types before using them.
    string name = (string)students[row, 0];
    int grade = (int)students[row, 1];

    Console.WriteLine($"{name} has grade {grade}");
}
