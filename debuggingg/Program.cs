int total = 10;
int count = 4;
double average = CalculateAverage(total, count);
Console.WriteLine($"Average {average}");

static double CalculateAverage(int total, int count)
{
    double result = (double) total / count;
    return result;
}