using System;

public static class AdventCalendar
{
    private const int DaysPerWeek = 7;
    private const int AdventSundays = 4;

    public static int CountCandles(DateTime date)
    {
        date = date.Date;
        DateTime christmasEve = new DateTime(date.Year, 12, 24);

        // Der vierte Advent fällt auf oder vor den 24. Dezember.
        DateTime fourthSunday = christmasEve.AddDays(-(int)christmasEve.DayOfWeek);
        DateTime firstSunday = fourthSunday.AddDays(-(AdventSundays - 1) * DaysPerWeek);

        if (date < firstSunday || date > christmasEve)
        {
            return 0;
        }

        return 1 + (date - firstSunday).Days / DaysPerWeek;
    }
}
