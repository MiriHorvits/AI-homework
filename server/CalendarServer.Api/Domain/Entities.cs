namespace CalendarServer.Api.Domain;

/// <summary>סוג האירוע בלוח השנה.</summary>
public enum EventType
{
    Special = 1,   // אירוע מיוחד
    Birthday = 2,  // יום הולדת (לועזי או עברי)
}

/// <summary>סוג התאריך של יום ההולדת.</summary>
public enum BirthdayCalendar
{
    Gregorian = 1,
    Hebrew = 2,
}

/// <summary>סוג התזכורת.</summary>
public enum ReminderKind
{
    TaskDue = 1,        // משימה להגשה (יום לפני + כל שעה עד אישור)
    Hallel = 2,         // הלל בראש חודש ובחגים (פעם ביום)
    CandleLighting = 3, // שעה לפני שבת / ערב חג
    SpecialEvent = 4,   // אירוע מיוחד (פעמיים ביום)
}

/// <summary>אירוע מיוחד או יום הולדת.</summary>
public class CalendarEvent
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public EventType Type { get; set; } = EventType.Special;

    /// <summary>תאריך לועזי של האירוע (או התאריך הלועזי של יום ההולדת העברי).</summary>
    public DateOnly EventDate { get; set; }

    /// <summary>האם האירוע חוזר מדי שנה.</summary>
    public bool RecurringYearly { get; set; }

    /// <summary>לשדה Type == Birthday: האם התאריך עברי.</summary>
    public BirthdayCalendar BirthdayCalendar { get; set; } = BirthdayCalendar.Gregorian;

    /// <summary>יום הולדת עברי: יום בחודש, חודש (1..13 לפי HDate), שנה עברית.</summary>
    public int? HebrewDay { get; set; }
    public int? HebrewMonth { get; set; }
    public int? HebrewYear { get; set; }

    /// <summary>שם קובץ התמונה השמור בתיקיית uploads (אם קיימת).</summary>
    public string? ImageFileName { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

/// <summary>משימה עם תאריך הגשה.</summary>
public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateOnly DueDate { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

/// <summary>מצב של תזכורת שהופקה (אישור קריאה / הפעם האחרונה שהופקה).</summary>
public class ReminderState
{
    public int Id { get; set; }
    public ReminderKind Kind { get; set; }

    /// <summary>מזהה ייחודי של התזכורת (למשל task:5:due-1d, hallel:2026-12-10).</summary>
    public string ReminderKey { get; set; } = string.Empty;

    /// <summary>הפעם האחרונה שהתזכורת הופקה.</summary>
    public DateTime? LastShownUtc { get; set; }

    /// <summary>האם המשתמש אישר קריאה.</summary>
    public bool Acknowledged { get; set; }
    public DateTime? AcknowledgedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

/// <summary>הגדרות המשתמש (שורה אחת).</summary>
public class UserSettings
{
    public int Id { get; set; }

    /// <summary>שם העיר לחישוב זמני הדלקת נרות (למשל "Jerusalem").</summary>
    public string City { get; set; } = "Jerusalem";

    /// <summary>דקות לפני השקיעה להדלקת נרות.</summary>
    public int CandleLightingMinutes { get; set; } = 18;

    /// <summary>האם להתייחס ללוח השנה של ארץ ישראל.</summary>
    public bool Israel { get; set; } = true;

    /// <summary>תזכורת אישית לחלונית הדלקת הנרות.</summary>
    public string? PersonalCandleReminder { get; set; }

    /// <summary>האם להציג תזכורת הלל גם בראש חודש.</summary>
    public bool HallelOnRoshChodesh { get; set; } = true;

    /// <summary>האם להציג תזכורת הלל בחגים.</summary>
    public bool HallelOnHolidays { get; set; } = true;

    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
