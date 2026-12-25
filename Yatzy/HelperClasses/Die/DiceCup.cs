using System;
using System.Collections.Generic;
using System.Text;

namespace Yatzy.HelperClasses.Dice;

public class DiceCup
{
    private Dice[] _dices;

    public int DiceAmount { get => _dices.Length; }

    public IReadOnlyCollection<Dice> Dices { get => _dices; }

    public DiceCup(Dice diceType, int diceAmount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(diceAmount);

        _dices = new Dice[diceAmount];
        GenerateDiceList(diceType);
    }

    private void GenerateDiceList(Dice diceType)
    {
        for (int diceIndex = 0; diceIndex < _dices.Length; diceIndex++)
        {
            _dices[diceIndex] = new Dice(
                random: diceType.Randomizer,
                minValue: diceType.DieMinValue,
                maxValue: diceType.DieMaxValue
            );
        }
    }
}
