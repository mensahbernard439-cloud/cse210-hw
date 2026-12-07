using System;

public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;

    public ChecklistGoal(string name, string description, int points, int target, int bonus, int amountCompleted = 0)
        : base(name, description, points)
    {
        _target = target;
        _bonus = bonus;
        _amountCompleted = amountCompleted;
    }

    public override int RecordEvent()
    {
        if (_amountCompleted >= _target)
        {
            Console.WriteLine($"'{Name}' has already reached its target of {_target} completions.");
            return 0;
        }

        _amountCompleted++;
        int earned = Points;

        if (_amountCompleted == _target)
        {
            earned += _bonus;
            Console.WriteLine($"Awesome! You finished '{Name}' ({_amountCompleted}/{_target}) and earned {Points} points + a {_bonus}-point bonus!");
        }
        else
        {
            Console.WriteLine($"Nice work! You recorded '{Name}' ({_amountCompleted}/{_target}) and earned {Points} points!");
        }

        return earned;
    }

    public override bool IsComplete()
    {
        return _amountCompleted >= _target;
    }

    public override string GetDetailsString()
    {
        string status = IsComplete() ? "[X]" : "[ ]";
        return $"{status} {Name} ({Description}) -- Currently completed: {_amountCompleted}/{_target}";
    }

    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal:{Name},{Description},{Points},{_bonus},{_amountCompleted},{_target}";
    }
}