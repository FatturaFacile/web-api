// <copyright file="LulCsvBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>Writes the Italian LUL (Libro Unico del Lavoro, Zucchetti compatible) CSV: one row per work day.</summary>
public static class LulCsvBuilder
{
    private const int EmployeeCodeLength = 8;

    /// <summary>Builds the file.</summary>
    /// <param name="records">The daily records.</param>
    /// <param name="names">The names of the users.</param>
    /// <returns>The text of the file.</returns>
    public static string Build(IEnumerable<DailyTimeRecord> records, IReadOnlyDictionary<Guid, string> names)
    {
        ArgumentNullException.ThrowIfNull(records);
        ArgumentNullException.ThrowIfNull(names);
        List<string> lines = ["MATRICOLA;COGNOME_NOME;DATA;ORA_INIZIO;ORA_FINE;ORE_LAVORATE;TIPO;NOTE;LUOGO_LAVORO"];
        foreach (var record in records)
        {
            var hours = (record.WorkedMinutes / 60m).ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',');
            lines.Add(string.Join(
                ';',
                record.UserId.ToString("N", CultureInfo.InvariantCulture)[..EmployeeCodeLength],
                CsvText.Escape(names.GetValueOrDefault(record.UserId)),
                record.WorkDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                Time(record.StartTime),
                Time(record.EndTime),
                hours,
                "ORD",
                CsvText.Escape(record.Note),
                record.WorkLocation ?? string.Empty));
        }

        return CsvText.Join(lines);
    }

    private static string Time(DateTime? utc) => utc is { } value ? TimeClock.ToLocal(value).ToString("HH:mm", CultureInfo.InvariantCulture) : string.Empty;
}
