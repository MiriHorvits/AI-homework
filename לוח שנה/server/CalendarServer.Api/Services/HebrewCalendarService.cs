using System.Globalization;

namespace CalendarServer.Api.Services;

/// <summary>מידע על יום בודד בלוח השנה העברי/לועזי.</summary>
public sealed record HebrewDayInfo(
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
    string? Parasha,
    bool IsErevHoliday,
    bool IsChag);

/// <summary>
/// חישוב לוח השנה העברי: המרת תאריכים, חגים, ראשי חודשים,
/// זמני הדלקת נרות והבדלה ופרשת השבוע.
/// </summary>
public static class HebrewCalendarService
{
    // --- המרת תאריכים ---

    private static readonly int[] GregorianMonthLengths = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31];

    private static bool IsGregorianLeap(int year) =>
        (year % 4 == 0 && year % 100 != 0) || year % 400 == 0;

    private static int GregorianDaysInMonth(int year, int month) =>
        month == 2 && IsGregorianLeap(year) ? 29 : GregorianMonthLengths[month - 1];

    /// <summary>מספר הימים מ-1/1/1 לספירה (Rata Die).</summary>
    public static int ToRataDie(DateOnly date) => date.DayNumber + 1;

    public static DateOnly FromRataDie(int rd) => DateOnly.FromDayNumber(rd - 1);

    /// <summary>המרת תאריך לועזי לתאריך עברי (יום, חודש, שנה).</summary>
    public static (int Day, int Month, int Year) ToHebrew(DateOnly date)
    {
        // אלגוריתם Dershowitz & Reingold, "Calendrical Calculations"
        var dayNumber = date.DayNumber;
        var approx = (int)Math.Floor((dayNumber - HebrewEpoch) / 365.24682220597794) + 1;
        var year = approx;
        while (HebrewNewYear(year).DayNumber > dayNumber) year--;
        while (HebrewNewYear(year + 1).DayNumber <= dayNumber) year++;

        var start = HebrewNewYear(year).DayNumber;
        var dayOfYear = dayNumber - start; // 0-based
        var month = 7; // תשרי
        var day = dayOfYear + 1;

        // חודשי השנה: תשרי, חשון, כסלו, טבת, שבט, (אדר א), אדר (ב), ניסן, אייר, סיון, תמוז, אב, אלול
        var lengths = HebrewMonthLengths(year);
        var monthIndex = 0;
        while (monthIndex < lengths.Length && day > lengths[monthIndex])
        {
            day -= lengths[monthIndex];
            monthIndex++;
        }

        month = MonthFromIndex(year, monthIndex);
        return (day, month, year);
    }

    // Epoch: RD של 1 תשרי א' (לפי חישוב hebcal: abs = EPOCH + elapsedDays, ו-RD = abs - 719162)
    private const int HebrewEpoch = -1373428;

    private static int[] HebrewMonthLengths(int year)
    {
        // סדר חודשי השנה החל מתשרי
        var lengths = new List<int>
        {
            30, // תשרי
            IsLongCheshvan(year) ? 30 : 29, // חשון
            IsShortKislev(year) ? 29 : 30,  // כסלו
            29, // טבת
            30, // שבט
        };
        if (IsHebrewLeapYear(year)) lengths.Add(30); // אדר א
        lengths.Add(29); // אדר / אדר ב
        lengths.AddRange([30, 29, 30, 29, 30, 29]); // ניסן, אייר, סיון, תמוז, אב, אלול
        return lengths.ToArray();
    }

    private static int MonthFromIndex(int year, int index)
    {
        // מיפוי אינדקס בסדר השנה (מתשרי) למספר החודש המקובל ב-HDate:
        // ניסן=1, אייר=2, סיון=3, תמוז=4, אב=5, אלול=6, תשרי=7, חשון=8, כסלו=9, טבת=10, שבט=11, אדר א=12, אדר ב=13
        var leap = IsHebrewLeapYear(year);
        return index switch
        {
            0 => 7,  // תשרי
            1 => 8,  // חשון
            2 => 9,  // כסלו
            3 => 10, // טבת
            4 => 11, // שבט
            5 => leap ? 12 : 13, // אדר א / אדר
            6 => leap ? 13 : 1,  // אדר ב / ניסן
            7 => 1,  // ניסן
            8 => 2,  // אייר
            9 => 3,  // סיון
            10 => 4, // תמוז
            11 => 5, // אב
            12 => 6, // אלול
            _ => 7,
        };
    }

    public static bool IsHebrewLeapYear(int year) => (7 * year + 1) % 19 < 7;

    private static int HebrewElapsedDays(int year)
    {
        var prevYear = year - 1;
        var monthsElapsed = 235 * (prevYear / 19) + 12 * (prevYear % 19) + ((prevYear % 19) * 7 + 1) / 19;
        var partsElapsed = 204 + 793 * (monthsElapsed % 1080);
        var hoursElapsed = 5 + 12 * monthsElapsed + 793 * (monthsElapsed / 1080) + partsElapsed / 1080;
        var parts = (partsElapsed % 1080) + 1080 * (hoursElapsed % 24);
        var day = 1 + 29 * monthsElapsed + hoursElapsed / 24;

        var altDay = day;
        if (parts >= 19440 ||
            (day % 7 == 2 && parts >= 9924 && !IsHebrewLeapYear(year)) ||
            (day % 7 == 1 && parts >= 16789 && IsHebrewLeapYear(prevYear)))
        {
            altDay++;
        }

        if (altDay % 7 is 0 or 3 or 5) altDay++;
        return altDay;
    }

    private static DateOnly HebrewNewYear(int year) =>
        DateOnly.FromDayNumber(HebrewEpoch + HebrewElapsedDays(year));

    private static int HebrewYearDays(int year) =>
        HebrewNewYear(year + 1).DayNumber - HebrewNewYear(year).DayNumber;

    private static bool IsLongCheshvan(int year) => HebrewYearDays(year) % 10 == 5;

    private static bool IsShortKislev(int year) => HebrewYearDays(year) % 10 == 3;

    /// <summary>המרת תאריך עברי לתאריך לועזי.</summary>
    public static DateOnly FromHebrew(int day, int month, int year)
    {
        var start = HebrewNewYear(year).DayNumber;
        var lengths = HebrewMonthLengths(year);
        var leap = IsHebrewLeapYear(year);

        // המרת מספר חודש (1..13) לאינדקס בסדר השנה
        var index = month switch
        {
            7 => 0, 8 => 1, 9 => 2, 10 => 3, 11 => 4,
            12 => leap ? 5 : 6,
            13 => leap ? 6 : 6,
            1 => leap ? 7 : 6,
            2 => leap ? 8 : 7,
            3 => leap ? 9 : 8,
            4 => leap ? 10 : 9,
            5 => leap ? 11 : 10,
            6 => leap ? 12 : 11,
            _ => 0,
        };

        var offset = 0;
        for (var i = 0; i < index && i < lengths.Length; i++) offset += lengths[i];
        return DateOnly.FromDayNumber(start + offset + day - 1);
    }

    // --- שמות עבריים ---

    private static readonly string[] HebrewMonthNames =
    [
        "", "ניסן", "אייר", "סיון", "תמוז", "אב", "אלול", "תשרי", "חשון", "כסלו", "טבת", "שבט", "אדר א׳", "אדר ב׳"
    ];

    public static string MonthName(int month, int year)
    {
        if (month == 12) return IsHebrewLeapYear(year) ? "אדר א׳" : "אדר";
        if (month == 13) return IsHebrewLeapYear(year) ? "אדר ב׳" : "אדר";
        return month is >= 1 and <= 13 ? HebrewMonthNames[month] : "";
    }

    private static readonly string[] HebrewDayNames =
    [
        "א׳", "ב׳", "ג׳", "ד׳", "ה׳", "ו׳", "ז׳", "ח׳", "ט׳", "י׳",
        "י״א", "י״ב", "י״ג", "י״ד", "ט״ו", "ט״ז", "י״ז", "י״ח", "י״ט", "כ׳",
        "כ״א", "כ״ב", "כ״ג", "כ״ד", "כ״ה", "כ״ו", "כ״ז", "כ״ח", "כ״ט", "ל׳"
    ];

    public static string DayName(int day) => day is >= 1 and <= 30 ? HebrewDayNames[day - 1] : day.ToString();

    private static readonly string[] HebrewYearLetters =
    [
        "", "א׳", "ב׳", "ג׳", "ד׳", "ה׳", "ו׳", "ז׳", "ח׳", "ט׳"
    ];

    /// <summary>שנה עברית באותיות (למשל תשפ״ז).</summary>
    public static string YearName(int year)
    {
        var thousands = year / 1000;
        var remainder = year % 1000;
        var hundreds = remainder / 100;
        var tens = (remainder % 100) / 10;
        var ones = remainder % 10;

        var sb = new System.Text.StringBuilder();
        if (thousands > 1) sb.Append(HebrewYearLetters[thousands]).Append('׳');
        if (hundreds > 0) sb.Append(HebrewYearLetters[hundreds]).Append('׳');
        if (tens == 1 && ones == 5) sb.Append("ט״ו");
        else if (tens == 1 && ones == 6) sb.Append("ט״ז");
        else
        {
            if (tens > 0) sb.Append(HebrewYearLetters[tens]);
            if (ones > 0) sb.Append(HebrewYearLetters[ones]);
            if (tens > 0 || ones > 0) sb.Append('׳');
        }
        return sb.ToString();
    }

    public static string HebrewDateString(DateOnly date)
    {
        var (day, month, year) = ToHebrew(date);
        return $"{DayName(day)} {MonthName(month, year)} {YearName(year)}";
    }

    // --- חגים ---

    public sealed record HolidayDef(string Name, bool IsChag, bool IsErev, bool IsRoshChodesh, bool IsHoliday);

    /// <summary>מחזיר את שם החג/מועד אם התאריך הוא חג (או null).</summary>
    public static HolidayDef? GetHoliday(DateOnly date)
    {
        var (day, month, year) = ToHebrew(date);
        var leap = IsHebrewLeapYear(year);

        // ראש השנה
        if (month == 7 && day == 1) return new("ראש השנה", true, false, false, true);
        if (month == 7 && day == 2) return new("ראש השנה", true, false, false, true);
        if (month == 6 && day == 29) return new("ערב ראש השנה", false, true, false, true);

        // יום כיפור
        if (month == 7 && day == 10) return new("יום כיפור", true, false, false, true);
        if (month == 7 && day == 9) return new("ערב יום כיפור", false, true, false, true);

        // סוכות
        if (month == 7 && day == 15) return new("סוכות", true, false, false, true);
        if (month == 7 && day == 14) return new("ערב סוכות", false, true, false, true);
        if (month == 7 && day == 22) return new("שמיני עצרת", true, false, false, true);
        if (month == 7 && day == 21) return new("הושענא רבה", false, true, false, true);
        if (month == 7 && day is >= 16 and <= 20) return new("חול המועד סוכות", false, false, false, true);

        // חנוכה
        if (month == 9 && day >= 25) return new("חנוכה", false, false, false, true);
        if (month == 10 && day <= (IsShortKislev(year) ? 2 : 3)) return new("חנוכה", false, false, false, true);

        // עשרה בטבת
        if (month == 10 && day == 10) return new("עשרה בטבת", false, false, false, true);

        // טו בשבט
        if (month == 11 && day == 15) return new("ט״ו בשבט", false, false, false, true);

        // פורים
        if (month == (leap ? 13 : 12) && day == 13) return new("ערב פורים", false, true, false, true);
        if (month == (leap ? 13 : 12) && day == 14) return new("פורים", false, false, false, true);
        if (month == (leap ? 13 : 12) && day == 15) return new("שושן פורים", false, false, false, true);

        // פסח
        if (month == 1 && day == 15) return new("פסח", true, false, false, true);
        if (month == 1 && day == 21) return new("שביעי של פסח", true, false, false, true);
        if (month == 1 && day == 14) return new("ערב פסח", false, true, false, true);
        if (month == 1 && day is >= 16 and <= 20) return new("חול המועד פסח", false, false, false, true);

        // ל"ג בעומר
        if (month == 2 && day == 18) return new("ל״ג בעומר", false, false, false, true);

        // שבועות
        if (month == 3 && day == 6) return new("שבועות", true, false, false, true);
        if (month == 3 && day == 5) return new("ערב שבועות", false, true, false, true);

        // צומות
        if (month == 4 && day == 17) return new("צום תמוז", false, false, false, true);
        if (month == 5 && day == 9) return new("תשעה באב", false, false, false, true);
        if (month == 5 && day == 8) return new("ערב תשעה באב", false, true, false, true);
        if (month == 6 && day == 3) return new("צום גדליה", false, false, false, true);

        // ראש חודש
        if (day == 1) return new("ראש חודש", false, false, true, true);
        if (day == 30) return new("ראש חודש", false, false, true, true);

        return null;
    }

    public static bool IsRoshChodesh(DateOnly date)
    {
        var (day, _, _) = ToHebrew(date);
        return day is 1 or 30;
    }

    public static bool IsHoliday(DateOnly date) => GetHoliday(date) is { IsHoliday: true };

    public static bool IsChag(DateOnly date) => GetHoliday(date) is { IsChag: true };

    public static bool IsErevHoliday(DateOnly date) => GetHoliday(date) is { IsErev: true };

    // --- זמני הדלקת נרות ---

    private sealed record CityInfo(string Name, double Latitude, double Longitude, double Elevation, string TimeZone, int DefaultCandleMinutes);

    private static readonly Dictionary<string, CityInfo> Cities = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Jerusalem"] = new("ירושלים", 31.76904, 35.21633, 786, "Asia/Jerusalem", 18),
        ["Tel Aviv"] = new("תל אביב", 32.0853, 34.7818, 0, "Asia/Jerusalem", 18),
        ["Haifa"] = new("חיפה", 32.7940, 34.9896, 0, "Asia/Jerusalem", 18),
        ["Beersheba"] = new("באר שבע", 31.2530, 34.7915, 0, "Asia/Jerusalem", 18),
        ["Bnei Brak"] = new("בני ברק", 32.0807, 34.8338, 0, "Asia/Jerusalem", 18),
        ["Ashdod"] = new("אשדוד", 31.8014, 34.6435, 0, "Asia/Jerusalem", 18),
        ["Netanya"] = new("נתניה", 32.3215, 34.8532, 0, "Asia/Jerusalem", 18),
        ["Petah Tikva"] = new("פתח תקווה", 32.0871, 34.8878, 0, "Asia/Jerusalem", 18),
        ["Rishon LeZion"] = new("ראשון לציון", 31.9730, 34.7925, 0, "Asia/Jerusalem", 18),
        ["Safed"] = new("צפת", 32.9646, 35.4960, 0, "Asia/Jerusalem", 18),
        ["Hebron"] = new("חברון", 31.5326, 35.0998, 0, "Asia/Jerusalem", 18),
        ["Tiberias"] = new("טבריה", 32.7940, 35.5300, 0, "Asia/Jerusalem", 18),
        ["Eilat"] = new("אילת", 29.5577, 34.9519, 0, "Asia/Jerusalem", 18),
        ["Modi'in"] = new("מודיעין", 31.8928, 35.0104, 0, "Asia/Jerusalem", 18),
        ["London"] = new("לונדון", 51.5074, -0.1278, 0, "Europe/London", 18),
        ["New York"] = new("ניו יורק", 40.7128, -74.0060, 0, "America/New_York", 18),
        ["Antwerp"] = new("אנטוורפן", 51.2194, 4.4025, 0, "Europe/Brussels", 18),
        ["Vienna"] = new("וינה", 48.2082, 16.3738, 0, "Europe/Vienna", 18),
        ["Zurich"] = new("ציריך", 47.3769, 8.5417, 0, "Europe/Zurich", 18),
        ["Lakewood"] = new("לייקווד", 40.0979, -74.2176, 0, "America/New_York", 18),
    };

    public static IReadOnlyList<string> CityNames => Cities.Keys.ToList();

    public static string CityDisplayName(string city) =>
        Cities.TryGetValue(city, out var info) ? info.Name : city;

    private static CityInfo GetCity(string city) =>
        Cities.TryGetValue(city, out var info) ? info : Cities["Jerusalem"];

    /// <summary>
    /// חישוב שקיעה לפי NOAA Solar Calculator (קירוב מדויק דיו לזמני הלכה).
    /// </summary>
    public static DateTime? Sunset(DateOnly date, string city, double latitudeOffset = 0)
    {
        var info = GetCity(city);
        var tz = TimeZoneInfo.FindSystemTimeZoneById(info.TimeZone);
        var offset = tz.GetUtcOffset(date.ToDateTime(TimeOnly.MinValue));
        var offsetHours = offset.TotalHours;

        var lat = info.Latitude + latitudeOffset;
        var lng = info.Longitude;

        // יום בשנה
        var n = date.DayOfYear;
        var gamma = 2 * Math.PI / 365 * (n - 1 + 0.5);

        var eqTime = 229.18 * (0.000075 + 0.001868 * Math.Cos(gamma) - 0.032077 * Math.Sin(gamma)
                               - 0.014615 * Math.Cos(2 * gamma) - 0.040849 * Math.Sin(2 * gamma));
        var decl = 0.006918 - 0.399912 * Math.Cos(gamma) + 0.070257 * Math.Sin(gamma)
                   - 0.006758 * Math.Cos(2 * gamma) + 0.000907 * Math.Sin(2 * gamma)
                   - 0.002697 * Math.Cos(3 * gamma) + 0.00148 * Math.Sin(3 * gamma);

        // זווית השקיעה: 90.833° (כולל שבירה אטמוספרית)
        var latRad = lat * Math.PI / 180;
        var cosHour = Math.Cos(90.833 * Math.PI / 180) / (Math.Cos(latRad) * Math.Cos(decl)) - Math.Tan(latRad) * Math.Tan(decl);
        if (cosHour < -1 || cosHour > 1) return null; // אין שקיעה ביום זה

        var hourAngle = Math.Acos(cosHour) * 180 / Math.PI;
        var sunsetMinutes = 720 - 4 * (lng + hourAngle) - eqTime + offsetHours * 60;
        var midnight = date.ToDateTime(TimeOnly.MinValue);
        return midnight.AddMinutes(sunsetMinutes);
    }

    /// <summary>זמן הדלקת נרות: שקיעה פחות הדקות שהוגדרו.</summary>
    public static DateTime? CandleLightingTime(DateOnly date, string city, int minutesBefore)
    {
        var sunset = Sunset(date, city);
        return sunset?.AddMinutes(-minutesBefore);
    }

    /// <summary>זמן הבדלה: שקיעה + 42 דקות (ברירת מחדל).</summary>
    public static DateTime? HavdalahTime(DateOnly date, string city, int minutesAfter = 42)
    {
        var sunset = Sunset(date, city);
        return sunset?.AddMinutes(minutesAfter);
    }

    // --- פרשת השבוע ---

    private static readonly string[] Parashot =
    [
        "בראשית", "נח", "לך לך", "וירא", "חיי שרה", "תולדות", "ויצא", "וישלח", "וישב", "מקץ",
        "ויגש", "ויחי", "שמות", "וארא", "בא", "בשלח", "יתרו", "משפטים", "תרומה", "תצוה",
        "כי תשא", "ויקהל", "פקודי", "ויקרא", "צו", "שמיני", "תזריע", "מצרע", "אחרי מות", "קדושים",
        "אמור", "בהר", "בחוקותי", "במדבר", "נשא", "בהעלותך", "שלח", "קרח", "חקת", "בלק",
        "פינחס", "מטות", "מסעי", "דברים", "ואתחנן", "עקב", "ראה", "שופטים", "כי תצא", "כי תבוא",
        "ניצבים", "וילך", "האזינו", "וזאת הברכה"
    ];

    /// <summary>פרשת השבוע (קירוב: מחזור שבועי לפי מספר השבוע מ-שמחת תורה).</summary>
    public static string? Parasha(DateOnly date)
    {
        if (date.DayOfWeek != DayOfWeek.Saturday) return null;
        var (_, _, year) = ToHebrew(date);
        // שמחת תורה = כ״ב תשרי (או כ״ג בחו״ל); מתחילים מבראשית בשבת שלאחריה
        var simchatTorah = FromHebrew(22, 7, year);
        if (date <= simchatTorah) return null;
        var weeks = (date.DayNumber - simchatTorah.DayNumber) / 7;
        if (weeks < 0 || weeks >= Parashot.Length) return null;
        return Parashot[weeks];
    }

    /// <summary>מידע מלא על יום בודד.</summary>
    public static HebrewDayInfo GetDayInfo(DateOnly date, string city, int candleMinutes, bool israel = true)
    {
        var (day, month, year) = ToHebrew(date);
        var holiday = GetHoliday(date);
        var isShabbat = date.DayOfWeek == DayOfWeek.Saturday;
        var isFriday = date.DayOfWeek == DayOfWeek.Friday;
        var isErev = holiday?.IsErev == true;

        string? candle = null;
        string? havdalah = null;

        // הדלקת נרות: שישי, ערב חג, או ערב שבת
        if (isFriday || (isErev && !isShabbat))
        {
            var c = CandleLightingTime(date, city, candleMinutes);
            if (c.HasValue) candle = c.Value.ToString("HH:mm");
        }

        // הבדלה: שבת או סוף חג
        if (isShabbat || (holiday is { IsChag: true } && !isFriday))
        {
            var h = HavdalahTime(date, city);
            if (h.HasValue) havdalah = h.Value.ToString("HH:mm");
        }

        return new HebrewDayInfo(
            date,
            HebrewDateString(date),
            DayName(day),
            MonthName(month, year),
            year,
            isShabbat,
            holiday?.IsHoliday == true,
            holiday?.IsRoshChodesh == true,
            holiday?.Name,
            candle,
            havdalah,
            Parasha(date),
            isErev,
            holiday?.IsChag == true);
    }

    /// <summary>האם היום הוא יום שאמורים לומר בו הלל (ראש חודש או חג).</summary>
    public static bool IsHallelDay(DateOnly date, bool onRoshChodesh, bool onHolidays)
    {
        var holiday = GetHoliday(date);
        if (holiday is null) return false;
        if (onRoshChodesh && holiday.IsRoshChodesh) return true;
        if (onHolidays && holiday.IsChag) return true;
        // חנוכה ופורים גם כן אומרים בהם הלל
        if (onHolidays && holiday.Name is "חנוכה" or "פורים" or "שושן פורים") return true;
        return false;
    }
}
