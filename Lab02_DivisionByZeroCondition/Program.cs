Console.WriteLine("Lab 02 - Division By Zero Condition");

Console.Write("Enter first number: ");
decimal firstNumber = decimal.Parse(Console.ReadLine() ?? "0");

Console.Write("Enter second number: ");
decimal secondNumber = decimal.Parse(Console.ReadLine() ?? "0");

// This if condition prevents division by zero.
if (secondNumber == 0)
{
    Console.WriteLine("Cannot divide by zero");
    return;
}

decimal result = firstNumber / secondNumber;
Console.WriteLine($"Result: {result}");
