using System;

public class NegativeGoal : Goal
{
    public NegativeGoal(string name, string description, int points) 
        : base(name, description, points)
    {
    }

    public override int RecordEvent()
    {
        Console.WriteLine($"Oh no! Recording this habit cost you {GetPoints()} points. Keep trying!");
        return -GetPoints(); // Returns a negative value to deduct from total score
    }

    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        return $"[!] {GetName()} ({GetDescription()}) -- Penalty: -{GetPoints()} pts";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal:{GetName()}|{GetDescription()}|{GetPoints()}";
    }
}