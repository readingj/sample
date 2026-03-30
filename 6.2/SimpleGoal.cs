public class SimpleGoal : Goal
{
    private bool _done;

    public SimpleGoal(string title, string description, float points)
        : base(title, description, points)
    {
        _done = false;
    }

    public override float RecordEvent()
    {
        _done = true;
        return _points;
    }

    public override bool IsComplete()
    {
        return _done;
    }

    public override string ShowDetails()
    {
        string status = _done ? "[X]" : "[ ]";
        return $"{status} {_title} - {_description}";
    }

    public override string SaveString()
    {
        return $"SimpleGoal|{_title}|{_description}|{_points}|{_done}";
    }

    public static SimpleGoal Load(string[] parts)
    {
        string title = parts[1];
        string desc = parts[2];
        float pts = float.Parse(parts[3]);
        bool done = bool.Parse(parts[4]);
        SimpleGoal g = new SimpleGoal(title, desc, pts);
        if (done) g.RecordEvent();
        return g;
    }
}