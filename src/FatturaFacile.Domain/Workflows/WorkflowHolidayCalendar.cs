// <copyright file="WorkflowHolidayCalendar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Domain.Workflows;

/// <summary>
/// The public holidays written into business calendars: Swiss federal and cantonal days, Italian national days and an
/// optional patron saint. The cantonal lists are the commonly observed full-day holidays, a starting point to edit.
/// </summary>
public static class WorkflowHolidayCalendar
{
    private const string Swiss = "CH";

    private const string Italy = "IT";

    private static readonly Dictionary<string, (int Month, int Day, string Name)> PatronSaints = new(StringComparer.OrdinalIgnoreCase)
    {
        ["roma"] = (6, 29, "Santi Pietro e Paolo"),
        ["milano"] = (12, 7, "Sant'Ambrogio"),
        ["torino"] = (6, 24, "San Giovanni Battista"),
        ["firenze"] = (6, 24, "San Giovanni Battista"),
        ["genova"] = (6, 24, "San Giovanni Battista"),
        ["napoli"] = (9, 19, "San Gennaro"),
        ["bologna"] = (10, 4, "San Petronio"),
        ["palermo"] = (7, 15, "Santa Rosalia"),
        ["bari"] = (12, 6, "San Nicola"),
        ["venezia"] = (4, 25, "San Marco"),
        ["verona"] = (5, 21, "San Zeno"),
        ["trieste"] = (11, 3, "San Giusto"),
        ["cagliari"] = (10, 30, "San Saturnino"),
    };

    /// <summary>The holidays of one year, one per day, by date.</summary>
    /// <param name="country">"CH" or "IT".</param>
    /// <param name="year">The year.</param>
    /// <param name="canton">The Swiss canton (ZH, BE, AG, BS, LU, TI, GE, VD); others add nothing.</param>
    /// <param name="patronSaint">An Italian city or a literal "MM-DD".</param>
    /// <returns>The holidays.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The country is not supported.</exception>
    public static IReadOnlyList<WorkflowPublicHoliday> For(string country, int year, string? canton = null, string? patronSaint = null)
    {
        ArgumentNullException.ThrowIfNull(country);
        var holidays = country.ToUpperInvariant() switch
        {
            Swiss => SwissDays(year, canton?.ToUpperInvariant()),
            Italy => ItalianDays(year, patronSaint),
            _ => throw new ArgumentOutOfRangeException(nameof(country), country, "Holidays are available for CH and IT only."),
        };

        // A cantonal or patron day that falls on a national day appears once; the national one, listed first, wins.
        return [.. holidays.DistinctBy(h => h.Date).OrderBy(h => h.Date)];
    }

    private static List<WorkflowPublicHoliday> SwissDays(int year, string? canton)
    {
        var easter = TargetCalendar.Easter(year);
        static WorkflowPublicHoliday National(DateOnly date, string name) => new(date, name, WorkflowHolidayTypes.National, Swiss);
        WorkflowPublicHoliday Local(int month, int day, string name) => Movable(new DateOnly(year, month, day), name);
        WorkflowPublicHoliday Movable(DateOnly date, string name) => new(date, name, WorkflowHolidayTypes.Cantonal, canton);

        List<WorkflowPublicHoliday> holidays =
        [
            National(new DateOnly(year, 1, 1), "New Year's Day"),
            National(easter.AddDays(-2), "Good Friday"),
            National(easter.AddDays(1), "Easter Monday"),
            National(easter.AddDays(39), "Ascension Day"),
            National(easter.AddDays(50), "Whit Monday"),
            National(new DateOnly(year, 8, 1), "Swiss National Day"),
            National(new DateOnly(year, 12, 25), "Christmas Day"),
            National(new DateOnly(year, 12, 26), "St. Stephen's Day"),
        ];
        holidays.AddRange(canton switch
        {
            "ZH" => [Local(1, 2, "Berchtold's Day"), Local(5, 1, "Labour Day")],
            "BE" or "AG" => [Local(1, 2, "Berchtold's Day")],
            "BS" => [Local(5, 1, "Labour Day")],
            "LU" => [Movable(easter.AddDays(60), "Corpus Christi"), Local(8, 15, "Assumption Day"), Local(11, 1, "All Saints' Day"), Local(12, 8, "Immaculate Conception")],
            "TI" =>
            [
                Local(1, 6, "Epiphany"), Local(3, 19, "St. Joseph's Day"), Movable(easter.AddDays(60), "Corpus Christi"), Local(6, 29, "Saints Peter and Paul"),
                Local(8, 15, "Assumption Day"), Local(11, 1, "All Saints' Day"), Local(12, 8, "Immaculate Conception"),
            ],

            // The Thursday after the first Sunday of September.
            "GE" => [Movable(NthSunday(year, 1).AddDays(4), "Jeûne genevois"), Local(12, 31, "Restauration de la République")],

            // The Monday after the third Sunday of September.
            "VD" => [Local(1, 2, "Berchtold's Day"), Movable(NthSunday(year, 3).AddDays(1), "Lundi du Jeûne")],
            _ => Array.Empty<WorkflowPublicHoliday>(),
        });
        return holidays;
    }

    private static DateOnly NthSunday(int year, int n)
    {
        var first = new DateOnly(year, 9, 1);
        return first.AddDays(((7 - (int)first.DayOfWeek) % 7) + (7 * (n - 1)));
    }

    private static List<WorkflowPublicHoliday> ItalianDays(int year, string? patronSaint)
    {
        var easter = TargetCalendar.Easter(year);
        static WorkflowPublicHoliday National(DateOnly date, string name) => new(date, name, WorkflowHolidayTypes.National, Italy);
        WorkflowPublicHoliday Fixed(int month, int day, string name) => National(new DateOnly(year, month, day), name);

        List<WorkflowPublicHoliday> holidays =
        [
            Fixed(1, 1, "Capodanno"),
            Fixed(1, 6, "Epifania"),
            National(easter, "Pasqua"),
            National(easter.AddDays(1), "Lunedì dell'Angelo"),
            Fixed(4, 25, "Festa della Liberazione"),
            Fixed(5, 1, "Festa del Lavoro"),
            Fixed(6, 2, "Festa della Repubblica"),
            Fixed(8, 15, "Ferragosto"),
            Fixed(11, 1, "Ognissanti"),
            Fixed(12, 8, "Immacolata Concezione"),
            Fixed(12, 25, "Natale"),
            Fixed(12, 26, "Santo Stefano"),
        ];
        if (patronSaint is null)
        {
            return holidays;
        }

        if (PatronSaints.TryGetValue(patronSaint, out var saint))
        {
            holidays.Add(new WorkflowPublicHoliday(new DateOnly(year, saint.Month, saint.Day), saint.Name, WorkflowHolidayTypes.PatronSaint, patronSaint.ToUpperInvariant()));
        }
        else if (DateOnly.TryParseExact(
            string.Create(CultureInfo.InvariantCulture, $"{year:0000}-{patronSaint}"), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            holidays.Add(new WorkflowPublicHoliday(date, "Patron saint", WorkflowHolidayTypes.PatronSaint, Region: null));
        }

        return holidays;
    }
}
