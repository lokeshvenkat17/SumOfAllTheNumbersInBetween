int SumBetween(int firstNumber, int fastNumber)
{
    if (firstNumber > fastNumber)
    {
        (firstNumber, fastNumber) = (fastNumber, firstNumber);
    }

    int count = fastNumber - firstNumber + 1;
    return count * (firstNumber + fastNumber) / 2;
}

Console.WriteLine(SumBetween(2005, 2001));