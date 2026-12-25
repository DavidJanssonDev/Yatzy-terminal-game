using Yatzy.HelperClasses.Dice;

namespace Yatzy.Tests.DieTests;

public class DiceTests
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
        Dice dice = new(new FixedRandom());

        dice.Roll();

        Assert.Equal(4, dice.Value);

    }

    [Fact]
    public void Constructor_StoresMinAndMaxValue()
    {
        Dice dice = new(
            new FixedRandom(), 
            minValue: 0, 
            maxValue: 10
        );

        Assert.Equal(0, dice.DieMinValue);
        Assert.Equal(10, dice.DieMaxValue);
    }

    [Fact]
    public void Constructor_WithcoutRange_IsSixSided()
    {
        Dice dice = new(new FixedRandom());
        Assert.Equal(1, dice.DieMinValue);
        Assert.Equal(6, dice.DieMaxValue);
    }

    [Fact]
    public void Roll_IncludesMaxValue()
    {
        RecordingRandom random = new();
        Dice dice = new(random, minValue: 1, maxValue: 6, RandomRangeMode.Exclude);

        dice.Roll();

        Assert.Equal(1, random.Min);
        Assert.Equal(7, random.Max); // exclusive, so one above 6
    }
}
