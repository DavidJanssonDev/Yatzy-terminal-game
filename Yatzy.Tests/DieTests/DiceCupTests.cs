using System;
using System.Collections.Generic;
using System.Text;
using Yatzy.HelperClasses.Dice;

namespace Yatzy.Tests.DieTests;

public class DiceCupTests
{
    private class FixedRandom : Random
    {
        public override int Next(int minValue, int maxValue) => 4;
    }


    [Fact]
    public void Construct_DieCupWithSixSixSidedDices()
    {
        Dice diceType = new(new FixedRandom(), minValue: 1, maxValue: 6, mode: RandomRangeMode.Include);

        DiceCup diceCup = new(diceType, 6);

        foreach (Dice dice in diceCup.Dices)
        {
            Random randomizer = dice.Randomizer;
            int maxDiceValue = dice.DieMaxValue;
            int minDiceValue = dice.DieMinValue;

            Assert.IsType<FixedRandom>(randomizer);
            Assert.Equal(6, maxDiceValue);
            Assert.Equal(1, minDiceValue);

        }
        Assert.Equal(6, diceCup.DiceAmount);
    }
}
