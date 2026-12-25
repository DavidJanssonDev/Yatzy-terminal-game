using System;
using System.Linq;

namespace Yatzy.HelperClasses.Dice;


public class Dice
{
    public const int DeafultSideAmount = 6;
    private readonly DiceSide[] _sides;
    private readonly Random _randomizer;
    private DiceSide _currentSide;


    public int CurrentValue => _currentSide.Value;
    public int MaxValue => _sides.Max(side => side.Value);
    public int MinValue => _sides.Min(side => side.Value);


    public Dice(Random randomizer, int sideAmount = DeafultSideAmount)
        : this(randomizer, 1, sideAmount)
    {
    }

    public Dice(Random randomizer, int MinValue, int MaxValue)
        : this(randomizer, CreateSides(MinValue, MaxValue))
    {
    }


    public Dice(Random randomizer, DiceSide[] sides)
    {
        if (sides.Length == 0)
            throw new ArgumentException("A die needs at least one side.", nameof(sides));

        _randomizer = randomizer;
        _sides = [.. sides];
        RollDice();
    }


    private static DiceSide[] CreateSides(int minValue, int maxValue)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(maxValue, minValue);

        DiceSide[] sides = new DiceSide[maxValue - minValue + 1];

        for (int i = 0; i < sides.Length; i++)
        {
            sides[i] = new DiceSide(Value: minValue + i, SideNumber: i + 1);
        }

        return sides;
    }

    public void RollDice()
    {
        _currentSide = _sides[_randomizer.Next(0, _sides.Length)];

    }

}
