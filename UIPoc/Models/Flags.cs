namespace UIPooc.Models;

public enum FlagEntityType
{
    Holding = 0,
    Equity = 1,
}

public class Flags
{
    public int FlagId { get; set; }
    public int EntityId { get; set; }
    public FlagEntityType EntityType { get; set; }
    public bool FlagOn { get; set; }
    public DateOnly FlagDate { get; set; }
    public float FlagMax { get; set; }
    public float FlagMin { get; set; }
    public int DayPercentageThreshold { get; set; } = 5;
    public bool AllTimeHighLow { get; set; }
    public int MaxReminderDays { get; set; }
    public int ReminderDays { get; set; }
    public string FlagMessage { get; set; } = string.Empty;
    public bool IsDeleted { get; set; } = false;
}
