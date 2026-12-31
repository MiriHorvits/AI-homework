using CalendarServer.Api.Services;
using Xunit;

namespace CalendarServer.Tests;

public class HebrewCalendarServiceTests
{
    [Fact]
    public void ToHebrew_ConvertsKnownDates()
    {
        // 1 תשרי תשפ״ז = 12 בספטמבר 2026
        var rh = new DateOnly(2026, 9, 12);
        var (day, month, year) = HebrewCalendarService.ToHebrew(rh);
        Assert.Equal(1, day);
        Assert.Equal(7, month);
        Assert.Equal(5787, year);

        // 10 תשרי תשפ״ז = 21 בספטמבר 2026 (יום כיפור)
        var yk = HebrewCalendarService.ToHebrew(new DateOnly(2026, 9, 21));
        Assert.Equal((10, 7, 5787), yk);

        // 15 ניסן תשפ״ז = 22 באפריל 2027 (פסח)
        var pesach = HebrewCalendarService.ToHebrew(new DateOnly(2027, 4, 22));
        Assert.Equal((15, 1, 5787), pesach);

        // 6 סיון תשפ״ז = 11 ביוני 2027 (שבועות)
        var shavuot = HebrewCalendarService.ToHebrew(new DateOnly(2027, 6, 11));
        Assert.Equal((6, 3, 5787), shavuot);
    }

    [Fact]
    public void FromHebrew_RoundTrips()
    {
        var dates = new[]
        {
            new DateOnly(2026, 9, 12),
            new DateOnly(2026, 12, 31),
            new DateOnly(2027, 4, 22),
            new DateOnly(2027, 6, 11),
            new DateOnly(2027, 10, 2),
            new DateOnly(2028, 2, 29),
        };

        foreach (var date in dates)
        {
            var (day, month, year) = HebrewCalendarService.ToHebrew(date);
            var back = HebrewCalendarService.FromHebrew(day, month, year);
            Assert.Equal(date, back);
        }
    }

    [Fact]
    public void GetHoliday_DetectsMajorHolidays()
    {
        Assert.Equal("ראש השנה", HebrewCalendarService.GetHoliday(new DateOnly(2026, 9, 12))?.Name);
        Assert.Equal("יום כיפור", HebrewCalendarService.GetHoliday(new DateOnly(2026, 9, 21))?.Name);
        Assert.Equal("סוכות", HebrewCalendarService.GetHoliday(new DateOnly(2026, 9, 26))?.Name);
        Assert.Equal("פסח", HebrewCalendarService.GetHoliday(new DateOnly(2027, 4, 22))?.Name);
        Assert.Equal("שבועות", HebrewCalendarService.GetHoliday(new DateOnly(2027, 6, 11))?.Name);
        Assert.Equal("חנוכה", HebrewCalendarService.GetHoliday(new DateOnly(2026, 12, 4))?.Name);
        Assert.Equal("פורים", HebrewCalendarService.GetHoliday(new DateOnly(2027, 3, 23))?.Name);
    }

    [Fact]
    public void IsRoshChodesh_DetectsRoshChodesh()
    {
        // 1 טבת תשפ״ז = 11 בדצמבר 2026
        Assert.True(HebrewCalendarService.IsRoshChodesh(new DateOnly(2026, 12, 11)));
        // 30 כסלו = 10 בדצמבר 2026
        Assert.True(HebrewCalendarService.IsRoshChodesh(new DateOnly(2026, 12, 10)));
        Assert.False(HebrewCalendarService.IsRoshChodesh(new DateOnly(2026, 12, 15)));
    }

    [Fact]
    public void Sunset_ReturnsReasonableTimeForJerusalem()
    {
        var sunset = HebrewCalendarService.Sunset(new DateOnly(2026, 12, 4), "Jerusalem");
        Assert.NotNull(sunset);
        var local = sunset!.Value;
        Assert.InRange(local.Hour, 16, 17);
        Assert.InRange(local.Minute, 0, 59);
    }

    [Fact]
    public void CandleLighting_IsMinutesBeforeSunset()
    {
        var date = new DateOnly(2026, 12, 4);
        var sunset = HebrewCalendarService.Sunset(date, "Jerusalem")!.Value;
        var candle = HebrewCalendarService.CandleLightingTime(date, "Jerusalem", 18)!.Value;
        Assert.Equal(18, (sunset - candle).TotalMinutes, 0);
    }

    [Fact]
    public void IsHallelDay_DetectsRoshChodeshAndHolidays()
    {
        Assert.True(HebrewCalendarService.IsHallelDay(new DateOnly(2026, 12, 11), true, true)); // ראש חודש טבת
        Assert.True(HebrewCalendarService.IsHallelDay(new DateOnly(2026, 9, 12), true, true));  // ראש השנה
        Assert.True(HebrewCalendarService.IsHallelDay(new DateOnly(2026, 12, 4), true, true)); // חנוכה
        Assert.False(HebrewCalendarService.IsHallelDay(new DateOnly(2026, 12, 15), true, true));
    }

    [Fact]
    public void HebrewDateString_FormatsGematriya()
    {
        var s = HebrewCalendarService.HebrewDateString(new DateOnly(2026, 9, 12));
        Assert.Contains("תשרי", s);
        Assert.Contains("תשפ״ז", s);
    }
}
