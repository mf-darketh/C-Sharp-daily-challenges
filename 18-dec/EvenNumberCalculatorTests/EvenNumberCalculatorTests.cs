using EvenNumberCalculatorApp;
using Xunit;

namespace EvenNumberCalculatorTests;

public class EvenNumberCalculatorTests
{
    private readonly EvenNumberCalculator _calculator = new();

    [Fact]
    public void SumsOnlyEvenNumbers()
    {
        var numbers = new List<int> { 1, 2, 3, 4, 5, 6 };

        int result = _calculator.SumEvenNumbers(numbers);

        Assert.Equal(12, result);
    }

    [Fact]
    public void IncludesNegativeEvenNumbers()
    {
        var numbers = new List<int> { -4, -3, 2, 5 };

        int result = _calculator.SumEvenNumbers(numbers);

        Assert.Equal(-2, result);
    }

    [Fact]
    public void ReturnsZeroWhenNoEvenNumbersExist()
    {
        var numbers = new List<int> { 1, 3, 5, 7 };

        int result = _calculator.SumEvenNumbers(numbers);

        Assert.Equal(0, result);
    }

    [Fact]
    public void DoesNotModifyOriginalCollection()
    {
        var numbers = new List<int> { 2, 3, 4 };
        var original = new List<int>(numbers);

        _calculator.SumEvenNumbers(numbers);

        Assert.Equal(original, numbers);
    }

    [Fact]
    public void ThrowsWhenCollectionIsNull()
    {
        Assert.Throws<ArgumentNullException>(
            () => _calculator.SumEvenNumbers(null!)
        );
    }
}
