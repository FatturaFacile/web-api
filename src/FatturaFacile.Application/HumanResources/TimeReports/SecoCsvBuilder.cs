// <copyright file="SecoCsvBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>Writes the Swiss SECO working time CSV (art. 46 LL, art. 73 OLL 1): one row per work day.</summary>
public static class SecoCsvBuilder
{
    /// <summary>Builds the file.</summary>
    /// <param name="records">The daily records.</param>
    /// <param name="names">The names of the users.</param>
    /// <param name="nightWorkers">The users who regularly work at night.</param>
    /// <returns>The text of the file, without the byte order mark.</returns>
    public static string Build(IEnumerable<DailyTimeRecord> records, IReadOnlyDictionary<Guid, string> names, IReadOnlySet<Guid> nightWorkers)
    {
        ArgumentNullException.ThrowIfNull(records);
        ArgumentNullException.ThrowIfNull(names);
        ArgumentNullException.ThrowIfNull(nightWorkers);
        List<string> lines = ["Mitarbeiter-Nr;Name;Datum;Arbeitsbeginn;Arbeitsende;Pausen-Min;Arbeitszeit-Min;Nachtarbeit;Bemerkung;Arbeitsort"];
        foreach (var record in records)
        {
            lines.Add(string.Join(
                ';',
                CsvText.Escape(record.UserId.ToString("D", CultureInfo.InvariantCulture)),
                CsvText.Escape(names.GetValueOrDefault(record.UserId)),
                record.WorkDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
                Time(record.StartTime),
                Time(record.EndTime),
                Break(record).ToString(CultureInfo.InvariantCulture),
                record.WorkedMinutes.ToString(CultureInfo.InvariantCulture),
                nightWorkers.Contains(record.UserId) ? "J" : "N",
                CsvText.Escape(record.Note),
                record.WorkLocation ?? string.Empty));
        }

        return CsvText.Join(lines);
    }

    private static int Break(DailyTimeRecord record) =>
        record is { StartTime: { } start, EndTime: { } end, WorkedMinutes: > 0 }
            ? Math.Max(0, (int)(end - start).TotalMinutes - record.WorkedMinutes)
            : 0;

    private static string Time(DateTime? utc) => utc is { } value ? TimeClock.ToLocal(value).ToString("HH:mm", CultureInfo.InvariantCulture) : string.Empty;
}
