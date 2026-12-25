using Yatzy.HelperClasses.Die;

namespace Yatzy.Tests;

public class DieTests
{
    private class FixedRandom : Random
    {
        public override int Next(int minValue, int maxValue) => 4;
    }


    // Remembers what the die asked for 
    private class RecordingRandom : Random
    {
        public int Min { get; private set; }
        public int Max { get; private set;  }
        public override int Next(int minValue, int maxValue)
        {
            Min = minValue;
            Max = maxValue;

            return minValue;
        }
        
    }

    [Fact]
    public void Roll_SetsValueFromRandom()
    {
        Die die = new(new FixedRandom());

        die.Roll();

        Assert.Equal(4, die.Value);

    }

    [Fact]
    public void Constructor_StoresMinAndMaxValue()
    {
        Die die = new(
            new FixedRandom(), 
            minValue: 0, 
            maxValue: 10
        );

        Assert.Equal(0, die.DieMinValue);
        Assert.Equal(10, die.DieMaxValue);
    }

    [Fact]
    public void Constructor_WithcoutRange_IsSixSided()
    {
        Die die = new(new FixedRandom());
        Assert.Equal(1, die.DieMinValue);
        Assert.Equal(6, die.DieMaxValue);
    }

    [Fact]
    public void Roll_IncludesMaxValue()
    {
        RecordingRandom random = new();
        Die die = new(random, minValue: 1, maxValue: 6, RandomizeMode.Exclude);

        die.Roll();

        Assert.Equal(1, random.Min);
        Assert.Equal(7, random.Max); // exclusive, so one above 6
    }
}
