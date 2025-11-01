//iliya alizadeh
//question 5

double sumProduct = 0;
double sumWeight = 0;

Console.WriteLine("enter 0 for both to stop");

while (true)
{
    double number = ReadDouble("enter a number");
    double weight = ReadDouble("enter a weight", allowNegative: false);

    if (number == 0 && weight == 0)
    {
        break;
    }

    sumProduct += number * weight;
    sumWeight += weight;
}

if (sumWeight == 0)
{
    Console.WriteLine("No weight entered");
}
else
{
    double weightedAverage = sumProduct / sumWeight;
    Console.WriteLine($"Weighted Average is : {weightedAverage}");
}


static double ReadDouble(string prompt, bool allowNegative = true)
{
    double value;

    while (true)
    {
        Console.WriteLine(prompt);
        string? input = Console.ReadLine();

        if (!double.TryParse(input, out value))
        {
            Console.WriteLine("try again");
            continue;
        }

        if (!allowNegative && value < 0)
        {
            Console.WriteLine("weight can not be negative");
            continue;
        }

        return value;
    }
}