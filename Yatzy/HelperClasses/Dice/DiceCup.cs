using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Yatzy.HelperClasses.Dice;

public class DiceCup
{
    private readonly List<Dice> _inCup = [];
    private readonly List<Dice> _held = [];

    public IReadOnlyList<Dice> InCup => _inCup;
    public IReadOnlyList<Dice> Held => _held;

    public DiceCup(Random random, int diceCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(diceCount);

        for (int i = 0; i < diceCount; i++)
        {
            _inCup.Add(new Dice(random));
        }
    }

    public void Roll()
    {
        foreach (Dice dice in _inCup)
        {
            dice.RollDice();
        }
    }


    public void Hold(int index)
    {
        Move(index, from: _inCup, to: _held);
    }

    public void Release(int index)
    {
        Move(index, from: _held, to: _inCup);
    }

    public void ReleaseAll()
    {
        _inCup.AddRange(_held);
        _held.Clear();
    }

    private static void Move(int index, List<Dice> from, List<Dice> to)
    {
        Dice dice = from[index];

        from.RemoveAt(index);
        to.Add(dice);
    }
}
