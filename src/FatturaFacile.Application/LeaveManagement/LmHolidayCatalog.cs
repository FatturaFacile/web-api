// <copyright file="LmHolidayCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Application.TimeTracking;
using FatturaFacile.Domain.LeaveManagement;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>
/// The statutory holidays of Switzerland (the federal days and the 26 cantons) and of Italy (the national days and the patron saint
/// of a municipality), with the rule for a holiday that falls on a Sunday.
/// </summary>
public static partial class LmHolidayCatalog
{
    private const int AscensionOffset = 39;

    private static readonly string[] Berchtold = ["AG", "BE", "FR", "GL", "JU", "LU", "NE", "OW", "SH", "SO", "TG", "VD", "ZG", "ZH"];

    private static readonly string[] Epiphany = ["SZ", "TI", "UR"];

    private static readonly string[] SaintJoseph = ["NW", "SZ", "TI", "UR", "VS"];

    private static readonly string[] WithoutGoodFriday = ["TI", "VS"];

    private static readonly string[] WithoutEasterMonday = ["VS"];

    private static readonly string[] LabourDay = ["BL", "BS", "JU", "NE", "SH", "TG", "TI", "ZH"];

    private static readonly string[] CorpusChristi = ["AI", "FR", "JU", "LU", "NW", "OW", "SO", "SZ", "TI", "UR", "VS", "ZG"];

    private static readonly string[] Assumption = ["AI", "FR", "JU", "LU", "NW", "OW", "SO", "SZ", "TI", "UR", "VS", "ZG"];

    private static readonly string[] AllSaints = ["AI", "FR", "GL", "JU", "LU", "NW", "OW", "SG", "SO", "SZ", "TI", "UR", "VS", "ZG"];

    private static readonly string[] ImmaculateConception = ["AI", "FR", "LU", "NW", "OW", "SZ", "TI", "UR", "VS", "ZG"];

    private static readonly string[] WithoutSaintStephen = ["GE", "JU", "NE", "VD", "VS"];

    /// <summary>Gets the 26 Swiss cantons.</summary>
    public static IReadOnlyList<string> SwissCantons { get; } =
    [
        "AG", "AI", "AR", "BE", "BL", "BS", "FR", "GE", "GL", "GR", "JU", "LU", "NE",
        "NW", "OW", "SG", "SH", "SO", "SZ", "TG", "TI", "UR", "VD", "VS", "ZG", "ZH",
    ];

    /// <summary>Gets the patron saints of the Italian cities the catalog knows, by lower case city name.</summary>
    public static IReadOnlyDictionary<string, LmPatronSaintDto> ItalianPatronSaints { get; } = new Dictionary<string, LmPatronSaintDto>(StringComparer.Ordinal)
    {
        ["milano"] = Saint(12, 7, "Sant'Ambrogio", "MI"),
        ["roma"] = Saint(6, 29, "SS. Pietro e Paolo", "RM"),
        ["torino"] = Saint(6, 24, "San Giovanni Battista", "TO"),
        ["firenze"] = Saint(6, 24, "San Giovanni Battista", "FI"),
        ["genova"] = Saint(6, 24, "San Giovanni Battista", "GE"),
        ["napoli"] = Saint(9, 19, "San Gennaro", "NA"),
        ["bologna"] = Saint(10, 4, "San Petronio", "BO"),
        ["venezia"] = Saint(4, 25, "San Marco", "VE"),
        ["verona"] = Saint(5, 21, "San Zeno", "VR"),
        ["padova"] = Saint(6, 13, "Sant'Antonio", "PD"),
        ["trieste"] = Saint(11, 3, "San Giusto", "TS"),
        ["palermo"] = Saint(7, 15, "Santa Rosalia", "PA"),
        ["bari"] = Saint(12, 6, "San Nicola", "BA"),
        ["como"] = Saint(8, 31, "Sant'Abbondio", "CO"),
        ["varese"] = Saint(5, 8, "San Vittore", "VA"),
        ["bergamo"] = Saint(8, 26, "Sant'Alessandro", "BG"),
        ["brescia"] = Saint(2, 15, "SS. Faustino e Giovita", "BS"),
        ["cagliari"] = Saint(10, 30, "San Saturnino", "CA"),
    };

    [GeneratedRegex("^(?<month>\\d{2})-(?<day>\\d{2})$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex MonthDay { get; }

    /// <summary>Generates the holidays of a country, canton or municipality and year, in date order.</summary>
    /// <param name="country">The country, CH or IT.</param>
    /// <param name="year">The year.</param>
    /// <param name="cantonOrProvince">The Swiss canton (Ticino when missing).</param>
    /// <param name="municipalityName">The Italian municipality.</param>
    /// <param name="patronSaintMonthDay">The day of the patron saint (MM-DD).</param>
    /// <param name="patronSaintName">The patron saint.</param>
    /// <param name="sundayRule">The rule for a holiday on a Sunday.</param>
    /// <returns>The holidays.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The country, canton or day of the patron saint is not valid.</exception>
    public static IReadOnlyList<LmHolidayEntryDto> Generate(
        string country,
        int year,
        string? cantonOrProvince,
        string? municipalityName,
        string? patronSaintMonthDay,
        string? patronSaintName,
        string sundayRule)
    {
        ArgumentNullException.ThrowIfNull(country);
        ArgumentNullException.ThrowIfNull(sundayRule);
        var upper = country.Trim().ToUpperInvariant();
        return upper switch
        {
            LmCountries.Switzerland => Swiss(year, cantonOrProvince, sundayRule),
            LmCountries.Italy => Italian(year, municipalityName, patronSaintMonthDay, patronSaintName, sundayRule),
            _ => throw LmErrors.UnsupportedCountry(),
        };
    }

    private static LmPatronSaintDto Saint(int month, int day, string name, string province) =>
        new() { Month = month, Day = day, Name = name, Province = province };

    private static IReadOnlyList<LmHolidayEntryDto> Swiss(int year, string? cantonOrProvince, string sundayRule)
    {
        var code = string.IsNullOrWhiteSpace(cantonOrProvince) ? "TI" : cantonOrProvince.Trim().ToUpperInvariant();
        if (!SwissCantons.Contains(code, StringComparer.Ordinal))
        {
            throw LmErrors.InvalidCanton();
        }

        var easter = DateOnly.FromDateTime(SwissHolidayCalendar.EasterSunday(year));
        List<(DateOnly Date, string Name, string Scope)> entries =
        [
            (new DateOnly(year, 1, 1), "Capodanno / Neujahr / Nouvel An", "federal"),
            (easter.AddDays(AscensionOffset), "Ascensione / Auffahrt / Ascension", "federal"),
            (new DateOnly(year, 8, 1), "Festa nazionale svizzera / Bundesfeier / Fête nationale", "federal"),
            (new DateOnly(year, 12, 25), "Natale / Weihnachten / Noël", "federal"),
        ];

        void AddIf(bool condition, DateOnly date, string name)
        {
            if (condition)
            {
                entries.Add((date, name, "cantonal"));
            }
        }

        AddIf(Berchtold.Contains(code, StringComparer.Ordinal), new DateOnly(year, 1, 2), "San Bertoldo / Berchtoldstag");
        AddIf(Epiphany.Contains(code, StringComparer.Ordinal), new DateOnly(year, 1, 6), "Epifania / Dreikönigstag");
        AddIf(string.Equals(code, "NE", StringComparison.Ordinal), new DateOnly(year, 3, 1), "Instauration de la République (NE)");
        AddIf(SaintJoseph.Contains(code, StringComparer.Ordinal), new DateOnly(year, 3, 19), "San Giuseppe / Josefstag");
        AddIf(!WithoutGoodFriday.Contains(code, StringComparer.Ordinal), easter.AddDays(-2), "Venerdì Santo / Karfreitag / Vendredi Saint");
        AddIf(!WithoutEasterMonday.Contains(code, StringComparer.Ordinal), easter.AddDays(1), "Lunedì di Pasqua / Ostermontag / Lundi de Pâques");
        AddIf(string.Equals(code, "GL", StringComparison.Ordinal), NaefelserFahrt(year, easter), "Näfelser Fahrt (GL)");
        AddIf(LabourDay.Contains(code, StringComparer.Ordinal), new DateOnly(year, 5, 1), "Festa del lavoro / Tag der Arbeit");
        AddIf(!WithoutEasterMonday.Contains(code, StringComparer.Ordinal), easter.AddDays(50), "Lunedì di Pentecoste / Pfingstmontag");
        AddIf(CorpusChristi.Contains(code, StringComparer.Ordinal), easter.AddDays(60), "Corpus Domini / Fronleichnam");
        AddIf(string.Equals(code, "JU", StringComparison.Ordinal), new DateOnly(year, 6, 23), "Commémoration du plébiscite jurassien (JU)");
        AddIf(string.Equals(code, "TI", StringComparison.Ordinal), new DateOnly(year, 6, 29), "SS. Pietro e Paolo (TI)");
        AddIf(Assumption.Contains(code, StringComparer.Ordinal), new DateOnly(year, 8, 15), "Assunzione / Mariä Himmelfahrt");
        AddIf(string.Equals(code, "GE", StringComparison.Ordinal), FirstSundayOfSeptember(year).AddDays(4), "Jeûne genevois (GE)");
        AddIf(string.Equals(code, "VD", StringComparison.Ordinal), FirstSundayOfSeptember(year).AddDays(15), "Lundi du Jeûne fédéral (VD)");
        AddIf(string.Equals(code, "OW", StringComparison.Ordinal), new DateOnly(year, 9, 25), "Bruderklausenfest / San Nicolao della Flüe (OW)");
        AddIf(AllSaints.Contains(code, StringComparer.Ordinal), new DateOnly(year, 11, 1), "Ognissanti / Allerheiligen");
        AddIf(ImmaculateConception.Contains(code, StringComparer.Ordinal), new DateOnly(year, 12, 8), "Immacolata / Mariä Empfängnis");
        AddIf(!WithoutSaintStephen.Contains(code, StringComparer.Ordinal), new DateOnly(year, 12, 26), "Santo Stefano / Stephanstag");
        AddIf(string.Equals(code, "GE", StringComparison.Ordinal), new DateOnly(year, 12, 31), "Restauration de la République (GE)");
        return Finalize(entries, sundayRule);
    }

    private static IReadOnlyList<LmHolidayEntryDto> Italian(int year, string? municipalityName, string? patronSaintMonthDay, string? patronSaintName, string sundayRule)
    {
        var easter = DateOnly.FromDateTime(SwissHolidayCalendar.EasterSunday(year));
        List<(DateOnly Date, string Name, string Scope)> entries =
        [
            (new DateOnly(year, 1, 1), "Capodanno", "national"),
            (new DateOnly(year, 1, 6), "Epifania", "national"),
            (easter, "Pasqua", "national"),
            (easter.AddDays(1), "Lunedì dell'Angelo (Pasquetta)", "national"),
            (new DateOnly(year, 4, 25), "Festa della Liberazione", "national"),
            (new DateOnly(year, 5, 1), "Festa dei Lavoratori", "national"),
            (new DateOnly(year, 6, 2), "Festa della Repubblica", "national"),
            (new DateOnly(year, 8, 15), "Assunzione (Ferragosto)", "national"),
            (new DateOnly(year, 11, 1), "Ognissanti", "national"),
            (new DateOnly(year, 12, 8), "Immacolata Concezione", "national"),
            (new DateOnly(year, 12, 25), "Natale", "national"),
            (new DateOnly(year, 12, 26), "Santo Stefano", "national"),
        ];
        if (PatronSaint(year, municipalityName, patronSaintMonthDay, patronSaintName) is { } patron)
        {
            entries.Add((patron.Date, patron.Name, "patron_saint"));
        }

        return Finalize(entries, sundayRule);
    }

    private static (DateOnly Date, string Name)? PatronSaint(int year, string? municipalityName, string? monthDay, string? name)
    {
        if (monthDay is not null && MonthDay.Match(monthDay.Trim()) is { Success: true } match)
        {
            var month = int.Parse(match.Groups["month"].Value, CultureInfo.InvariantCulture);
            var day = int.Parse(match.Groups["day"].Value, CultureInfo.InvariantCulture);
            if (month is < 1 or > 12 || day < 1 || day > DateTime.DaysInMonth(year, month))
            {
                throw LmErrors.InvalidPatronSaintDate();
            }

            var title = string.IsNullOrWhiteSpace(name) ? "Santo Patrono (" + (municipalityName ?? "Comune") + ")" : name.Trim();
            return (new DateOnly(year, month, day), title);
        }

        LmPatronSaintDto? preset = null;
        var known = !string.IsNullOrWhiteSpace(municipalityName) && ItalianPatronSaints.TryGetValue(municipalityName.Trim().ToLowerInvariant(), out preset);
        return known ? (new DateOnly(year, preset!.Month, preset.Day), "Santo Patrono — " + preset.Name) : null;
    }

    private static List<LmHolidayEntryDto> Finalize(List<(DateOnly Date, string Name, string Scope)> raw, string sundayRule)
    {
        var compensated = !string.Equals(sundayRule, LmSundayHolidayRules.None, StringComparison.Ordinal);
        return
        [
            .. raw.OrderBy(x => x.Date).Select(x =>
            {
                var sunday = x.Date.DayOfWeek == DayOfWeek.Sunday;
                return new LmHolidayEntryDto
                {
                    Date = LmDates.Text(x.Date),
                    Name = x.Name,
                    Scope = x.Scope,
                    IsSunday = sunday,
                    IsHalfDay = false,
                    PaidCompensationApplicable = sunday && compensated,
                };
            }),
        ];
    }

    private static DateOnly FirstSundayOfSeptember(int year)
    {
        var first = new DateOnly(year, 9, 1);
        return first.AddDays(((int)DayOfWeek.Sunday - (int)first.DayOfWeek + 7) % 7);
    }

    private static DateOnly NaefelserFahrt(int year, DateOnly easter)
    {
        var first = new DateOnly(year, 4, 1);
        var thursday = first.AddDays(((int)DayOfWeek.Thursday - (int)first.DayOfWeek + 7) % 7);
        return thursday > easter.AddDays(-7) && thursday < easter ? thursday.AddDays(7) : thursday;
    }
}
