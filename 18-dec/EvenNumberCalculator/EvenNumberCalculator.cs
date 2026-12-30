namespace EvenNumberCalculatorApp;

public class EvenNumberCalculator
{
    public int SumEvenNumbers(List<int> numbers)
        => numbers.Where(n => n % 2 == 0).Sum();
}
