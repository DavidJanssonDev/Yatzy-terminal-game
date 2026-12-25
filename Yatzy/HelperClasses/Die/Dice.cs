using System;
using System.Collections.Generic;
using System.Text;

namespace Yatzy.HelperClasses.Dice;

public enum RandomRangeMode
{
    Exclude,
    Include
}

public class Dice
{
    #region ReadOnly Values
    private readonly Random _diceRandomizer;
    private readonly int _dieMaxValue;
    private readonly int _dieMinValue;

    private readonly RandomRangeMode _randomMode;

    #endregion

    #region Getters / Setters
    public int DieMaxValue => _dieMaxValue;
    public int DieMinValue => _dieMinValue;
    public Random Randomizer => _diceRandomizer;
    public int Value { get; private set; }
    #endregion

    #region Constructors
    public Dice(Random random, int minValue = 1, int maxValue = 6, RandomRangeMode mode = RandomRangeMode.Include)
    {
        _diceRandomizer = random;
        _dieMaxValue = maxValue;
        _dieMinValue = minValue;
        _randomMode = mode;
    }
    #endregion

    #region Methods
    public void Roll()
    {
        if (_randomMode == RandomRangeMode.Include)
            Value = _diceRandomizer.Next(_dieMinValue, _dieMaxValue);
        else
            Value = _diceRandomizer.Next(_dieMinValue, _dieMaxValue + 1);
    }
    #endregion
}
