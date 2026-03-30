public class EternalGoal : Goal
{
    public EternalGoal(string title, string description, float points)
        : base(title, description, points)
    {
    }

    public override float RecordEvent()
    {
        return _points;
    }

    public override bool IsComplete()
    {
        return false; // Eternal goals never finish
    }

    public override string SaveString()
    {
        return $"EternalGoal|{_title}|{_description}|{_points}";
    }

    public static EternalGoal Load(string[] parts)
    {
        return new EternalGoal(parts[1], parts[2], float.Parse(parts[3]));
    }
}