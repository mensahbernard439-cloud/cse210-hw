using System;

public class NegativeGoal : Goal
{
    public NegativeGoal(string name, string description, int penaltyPoints)
        : base(name, description, Math.Abs(penaltyPoints))
    {
    }

    public override int RecordEvent()
    {
        Console.WriteLine($"Setback recorded for '{Name}'. You lose {Points} points.");
        return -Points;
    }

    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        return $"[!] {Name} ({Description}) -- Penalty: -{Points} pts";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal:{Name},{Description},{Points}";
    }
}