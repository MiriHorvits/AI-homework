using CalendarServer.Api.Domain;

namespace CalendarServer.Api.Contracts;

// ---------- אירועים ----------

public record EventDto(
    int Id,
    string Title,
    string? Description,
    EventType Type,
    DateOnly EventDate,
    bool RecurringYearly,
    BirthdayCalendar BirthdayCalendar,
    int? HebrewDay,
    int? HebrewMonth,
    int? HebrewYear,
    string? ImageUrl,
    DateTime CreatedAtUtc);

public record EventUpsertRequest(
    string Title,
    string? Description,
    EventType Type,
    DateOnly EventDate,
    bool RecurringYearly,
    BirthdayCalendar BirthdayCalendar,
    int? HebrewDay,
    int? HebrewMonth,
    int? HebrewYear);

// ---------- משימות ----------

public record TaskDto(
    int Id,
    string Title,
    string? Description,
    DateOnly DueDate,
    bool IsCompleted,
    DateTime? CompletedAtUtc,
    DateTime CreatedAtUtc);

public record TaskUpsertRequest(
    string Title,
    string? Description,
    DateOnly DueDate);

public record TaskCompleteRequest(bool IsCompleted);

// ---------- לוח השנה ----------

public record CalendarDayDto(
    DateOnly Date,
    string HebrewDate,
    string HebrewDay,
    string HebrewMonth,
    int HebrewYear,
    bool IsShabbat,
    bool IsHoliday,
    bool IsRoshChodesh,
    string? HolidayName,
    string? CandleLightingTime,
    string? HavdalahTime,
    string? Parasha);

public record CalendarMonthDto(
    int Year,
    int Month,
    string City,
    IReadOnlyList<CalendarDayDto> Days,
    IReadOnlyList<EventDto> Events,
    IReadOnlyList<TaskDto> Tasks);

// ---------- תזכורות ----------

public record ReminderDto(
    string Key,
    ReminderKind Kind,
    string Title,
    string Body,
    string? Subtitle,
    string? Detail,
    int? EventId,
    int? TaskId,
    DateOnly? Date,
    string? Time,
    string? ImageUrl,
    string? PersonalReminder,
    string? Icon);

public record ReminderCheckResponse(
    DateTime ServerTimeUtc,
    string ServerTimeLocal,
    IReadOnlyList<ReminderDto> Reminders);

public record ReminderAckRequest(string Key, ReminderKind Kind);

// ---------- הגדרות ----------

public record SettingsDto(
    string City,
    int CandleLightingMinutes,
    bool Israel,
    string? PersonalCandleReminder,
    bool HallelOnRoshChodesh,
    bool HallelOnHolidays);

public record SettingsUpdateRequest(
    string City,
    int CandleLightingMinutes,
    bool Israel,
    string? PersonalCandleReminder,
    bool HallelOnRoshChodesh,
    bool HallelOnHolidays);
