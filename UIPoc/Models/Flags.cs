namespace UIPooc.Models;

public enum FlagEntityType
{
    Holding = 0,
    Equity = 1,
}

public class Flags
{
    public int FlagId { get; set; }
    public int ParentId { get; set; }
    public int EntityId { get; set; }
    public FlagEntityType EntityType { get; set; }
    public bool FlagOn { get; set; }
    public DateOnly FlagDate { get; set;}
    public float FlagMax { get; set; }
    public float FlagMin { get; set; }
    public int DayPercentageThreshold { get; set; } = 5;
    public bool AllTimeHighLow { get; set; } = true;
    public int MaxReminderDays { get; set; } = 5;
    public int ReminderDays { get; set; } = 5;
    public string FlagMessage { get; set; } = string.Empty;
    public bool IsDeleted { get; set; } = false;

    public static Flags CreateDefault(int parentId, int entityId,  FlagEntityType entityType) => new()
    {
        EntityId = entityId,
        ParentId = parentId,
        EntityType = entityType,
        FlagOn = true,
        FlagDate = DateOnly.FromDateTime(DateTime.Today),
        FlagMax = 0,
        FlagMin = 0,
        DayPercentageThreshold = 5,
        AllTimeHighLow = true,
        MaxReminderDays = 5,
        ReminderDays = 5,
        FlagMessage = "New Flag",
    };
}
