using CalendarServer.Api.Services;
using Xunit;
using Xunit.Abstractions;

namespace CalendarServer.Tests;

public class DebugTests(ITestOutputHelper output)
{
    [Fact]
    public void Debug_NewYear()
    {
        var d = new DateOnly(2026, 9, 12);
        output.WriteLine($"DayNumber={d.DayNumber}");
        output.WriteLine($"FromHebrew(1,7,5787)={HebrewCalendarService.FromHebrew(1, 7, 5787)}");
        output.WriteLine($"FromHebrew(1,7,5788)={HebrewCalendarService.FromHebrew(1, 7, 5788)}");
        output.WriteLine($"FromHebrew(1,7,5786)={HebrewCalendarService.FromHebrew(1, 7, 5786)}");
        var (day, month, year) = HebrewCalendarService.ToHebrew(d);
        output.WriteLine($"ToHebrew: {day}/{month}/{year}");
    }
}
