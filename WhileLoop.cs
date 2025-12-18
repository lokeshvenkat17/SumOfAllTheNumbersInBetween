int SumBetween(int firstNumber, int lastNumber)
{
    if (lastNumber < firstNumber)
    {
        return 0;
    }

    int sum = 0;
    int current = firstNumber;

    while (current <= lastNumber)
    {
        sum += current;
        current++;
    }

    return sum;
}

Console.WriteLine(SumBetween(5, 10));