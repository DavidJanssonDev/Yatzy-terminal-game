using System;
using System.Collections.Generic;
using System.Text;
using Yatzy.HelperClasses.Dice;

namespace Yatzy.Tests.DieTests;

public class DiceCupTests
{
    private class FixedRandom : Random
    {
        public int Index { get; set; }

        public override int Next(int minValue, int maxValue) => Index;
    }


    [Fact]
    public void NewCup_HasAllDiceInCup()
    {
        DiceCup cup = new(new FixedRandom(), 5);

        Assert.Equal(5, cup.InCup.Count);
        Assert.Empty(cup.Held);
    }

    [Fact]
    public void NewCup_WithZeroDice_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new DiceCup(new FixedRandom(), 0));
    }
   
    [Fact]
    public void Hold_MovesDieOutOfCup()
    {
        DiceCup cup = new(new FixedRandom(), 5);
        Dice die = cup.InCup[2];

        cup.Hold(2);

        Assert.DoesNotContain(die, cup.InCup);
        Assert.Contains(die, cup.Held);
        Assert.Equal(4, cup.InCup.Count);
    }

    [Fact]
    public void Roll_DoesNotChangeHeldDice()
    {
        FixedRandom random = new();
        DiceCup cup = new(random, 5);
        cup.Hold(0);

        random.Index = 5;
        cup.Roll();

        Assert.Equal(1, cup.Held[0].CurrentValue);
        Assert.All(cup.InCup, die => Assert.Equal(6, die.CurrentValue));
    }

    [Fact]
    public void Release_MovesDieBack()
    {
        DiceCup cup = new(new FixedRandom(), 5);
        cup.Hold(0);

        cup.Release(0);

        Assert.Equal(5, cup.InCup.Count);
        Assert.Empty(cup.Held);
    }

    [Fact]
    public void ReleaseAll_EmptiesHeld()
    {
        DiceCup cup = new(new FixedRandom(), 5);
        cup.Hold(0);
        cup.Hold(0);

        cup.ReleaseAll();

        Assert.Equal(5, cup.InCup.Count);
        Assert.Empty(cup.Held);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(5)]
    public void Hold_InvalidPosition_Throws(int index)
    {
        DiceCup cup = new(new FixedRandom(), 5);

        Assert.Throws<ArgumentOutOfRangeException>(() => cup.Hold(index));
    }

}
