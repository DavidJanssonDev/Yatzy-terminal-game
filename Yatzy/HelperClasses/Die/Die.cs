using System;
using System.Collections.Generic;
using System.Text;

namespace Yatzy.HelperClasses.Die;

public enum RandomizeMode
{
    Exclude,
    Include
}

public class Die
{
    #region ReadOnly Values
    private readonly Random _random;
    private readonly int _dieMaxValue;
    private readonly int _dieMinValue;

    private readonly RandomizeMode _randomMode;

    #endregion

    #region Getters / Setters
    public int DieMaxValue => _dieMaxValue;
    public int DieMinValue => _dieMinValue;
    public int Value { get; private set; }
    #endregion

    #region Constructors
    public Die(Random random, int minValue = 1, int maxValue = 6, RandomizeMode mode = RandomizeMode.Include)
    {
        _random = random;
        _dieMaxValue = maxValue;
        _dieMinValue = minValue;
        _randomMode = mode;
    }
    #endregion

    #region Methods
    public void Roll()
    {
        if (_randomMode == RandomizeMode.Include)
            Value = _random.Next(_dieMinValue, _dieMaxValue);
        else
            Value = _random.Next(_dieMinValue, _dieMaxValue + 1);
    }
    #endregion
}
