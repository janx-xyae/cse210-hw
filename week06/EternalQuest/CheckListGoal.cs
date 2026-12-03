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
        if (!IsComplete())
        {
            _amountCompleted++;
            int earnedPoints = GetPoints();

            if (_amountCompleted == _target)
            {
                earnedPoints += _bonus;
                Console.WriteLine($"* BONUS UNLOCKED! * You completed the checklist and earned {earnedPoints} total points!");
            }
            else
            {
                Console.WriteLine($"Progress recorded! You earned {earnedPoints} points.");
            }
            return earnedPoints;
        }

        Console.WriteLine("You have already completed all steps for this checklist goal.");
        return 0;
    }

    public override bool IsComplete()
    {
        return _amountCompleted >= _target;
    }

    public override string GetDetailsString()
    {
        string statusBox = IsComplete() ? "[X]" : "[ ]";
        return $"{statusBox} {GetName()} ({GetDescription()}) -- Currently completed: {_amountCompleted}/{_target}";
    }

    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal:{GetName()}|{GetDescription()}|{GetPoints()}|{_bonus}|{_target}|{_amountCompleted}";
    }
}