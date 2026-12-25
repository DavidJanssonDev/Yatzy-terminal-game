using Yatzy.HelperClasses.Dice;

namespace Yatzy.Tests.DieTests;

public class DiceTests
{
    private class FixedRandom : Random
    {
        public int Index { get; set; }
        public override int Next(int minValue, int maxValue) => Index;
    }




    [Fact]
    public void SideAmount_CreatesSidesFromOne()
    {
        Dice dice = new(new FixedRandom(), 6);


        Assert.Equal(1, dice.MinValue);
        Assert.Equal(6, dice.MaxValue);

    }

    [Fact]
    public void Range_IncludesBothEnds()
    {
        Dice die = new(new FixedRandom(), 3, 8);

        Assert.Equal(3, die.MinValue);
        Assert.Equal(8, die.MaxValue);
    }

    [Fact]
    public void RollDice_ChangesCurrentValue()
    {
        FixedRandom random = new();
        Dice dice = new(random, 6);

        random.Index = 5;
        dice.RollDice();
        
        Assert.Equal(6, dice.CurrentValue);
    }

    [Fact]
    public void CustomSides_CanRepeatValues()
    {
        FixedRandom random = new() { Index = 1 };
        DiceSide[] sides = [new(2, 1), new(2, 2), new(9, 3)];

        Dice dice = new(random, sides);

        Assert.Equal(2, dice.CurrentValue);
        Assert.Equal(9, dice.MaxValue);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void SideAmount_BelowOne_Throws(int sideAmount)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Dice(new FixedRandom(), sideAmount));
    }
    
    [Fact]
    public void EmptySides_Throws()
    {
        Assert.Throws<ArgumentException>(
            () => new Dice(new FixedRandom(), []));    
    }

}
