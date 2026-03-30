public class ChecklistGoal : Goal
{
    private int _progress;
    private int _target;
    private float _bonus;

    public ChecklistGoal(string title, string description, float points, int target, float bonus)
        : base(title, description, points)
    {
        _target = target;
        _bonus = bonus;
        _progress = 0;
    }

    public override float RecordEvent()
    {
        _progress++;
        if (_progress >= _target)
        {
            return _points + _bonus;
        }
        return _points;
    }

    public override bool IsComplete()
    {
        return _progress >= _target;
    }

    public override string ShowDetails()
    {
        string status = IsComplete() ? "[X]" : "[ ]";
        return $"{status} {_title} - {_description} ({_progress}/{_target})";
    }

    public override string SaveString()
    {
        return $"ChecklistGoal|{_title}|{_description}|{_points}|{_progress}|{_target}|{_bonus}";
    }

    public static ChecklistGoal Load(string[] parts)
    {
        string title = parts[1];
        string desc = parts[2];
        float pts = float.Parse(parts[3]);
        int progress = int.Parse(parts[4]);
        int target = int.Parse(parts[5]);
        float bonus = float.Parse(parts[6]);

        ChecklistGoal g = new ChecklistGoal(title, desc, pts, target, bonus);
        g._progress = progress;
        return g;
    }
}