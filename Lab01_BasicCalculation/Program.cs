Console.WriteLine("Lab 01 - Basic Calculation");

Console.Write("Enter first decimal number: ");
decimal firstNumber = decimal.Parse(Console.ReadLine() ?? "0");

Console.Write("Enter second decimal number: ");
decimal secondNumber = decimal.Parse(Console.ReadLine() ?? "0");

Console.Write("Enter operation (+, -, *, /): ");
string operation = Console.ReadLine() ?? "";

decimal result = 0;

// This if/else block chooses the arithmetic operation.
if (operation == "+")
{
    result = firstNumber + secondNumber;
}
else if (operation == "-")
{
    result = firstNumber - secondNumber;
}
else if (operation == "*")
{
    result = firstNumber * secondNumber;
}
else if (operation == "/")
{
    result = firstNumber / secondNumber;
}
else
{
    Console.WriteLine("Unknown operation.");
    return;
}

Console.WriteLine($"Result: {result}");
