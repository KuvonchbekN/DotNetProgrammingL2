Console.WriteLine("Lab 03 - Generic List<decimal>");

// List<decimal> stores only decimal numbers.
List<decimal> prices = new List<decimal>();

prices.Add(12.50m);
prices.Add(8.99m);
prices.Add(20.00m);

Console.WriteLine("Numbers in the list:");

foreach (decimal price in prices)
{
    Console.WriteLine(price);
}
