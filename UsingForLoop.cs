int SumBetween(int firstNumber, int lastNumber)
{
    int sum = 0;

    for (int i = firstNumber; i <= lastNumber; i++)
    {
        sum += i;
    }
    return sum;
}

Console.WriteLine(SumBetween(5,10));