public abstract class Goal
{
    protected string _title;
    protected string _description;
    protected float _points;

    public Goal(string title, string description, float points)
    {
        _title = title;
        _description = description;
        _points = points;
    }

    public abstract float RecordEvent();
    public abstract bool IsComplete();
    public virtual string ShowDetails()
    {
        return $"[ ] {_title} - {_description}";
    }
    public abstract string SaveString();
}