// <copyright file="SwitzerlandComplianceCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>Checks the Swiss rules on the breaks (art. 15 LL, art. 73 OLL 1) against daily records.</summary>
public static class SwitzerlandComplianceCalculator
{
    private const int QualifyingBreakFromMinutes = 420;

    private const int QualifyingBreakMinutes = 30;

    private static readonly (int After, int Required)[] Thresholds = [(540, 60), (420, 30), (330, 15)];

    /// <summary>Finds the days where the mandatory break was not taken (art. 15 LL): more than 5.5 hours need 15 minutes, more than 7 hours 30, more than 9 hours 60.</summary>
    /// <param name="records">The daily records.</param>
    /// <returns>The violations.</returns>
    public static IReadOnlyList<TimeComplianceAlertDto> CheckDailyBreaks(IEnumerable<DailyTimeRecord> records)
    {
        ArgumentNullException.ThrowIfNull(records);
        List<TimeComplianceAlertDto> violations = [];
        foreach (var record in records)
        {
            var taken = record.BreakMinutes ?? 0;
            var required = RequiredBreakMinutes(record.WorkedMinutes);
            if (required > 0 && taken < required)
            {
                violations.Add(new TimeComplianceAlertDto
                {
                    Type = "break_missing",
                    UserId = record.UserId,
                    Date = record.WorkDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    WorkedHours = Hours(record.WorkedMinutes),
                    RequiredBreakMinutes = required,
                    ActualBreakMinutes = taken,
                });
            }
        }

        return violations;
    }

    /// <summary>Finds the days of more than 7 hours without a recorded break of 30 minutes or more (art. 73 OLL 1).</summary>
    /// <param name="records">The daily records.</param>
    /// <returns>The violations.</returns>
    public static IReadOnlyList<TimeComplianceAlertDto> CheckQualifyingBreaks(IEnumerable<DailyTimeRecord> records)
    {
        ArgumentNullException.ThrowIfNull(records);
        List<TimeComplianceAlertDto> violations = [];
        foreach (var record in records.Where(x => x.WorkedMinutes > QualifyingBreakFromMinutes))
        {
            var taken = record.QualifyingBreakMinutes ?? 0;
            if (taken < QualifyingBreakMinutes)
            {
                violations.Add(new TimeComplianceAlertDto
                {
                    Type = "qualifying_break_missing",
                    UserId = record.UserId,
                    Date = record.WorkDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    WorkedHours = Hours(record.WorkedMinutes),
                    QualifyingBreakMinutes = taken,
                });
            }
        }

        return violations;
    }

    private static decimal Hours(int minutes) => Math.Round(minutes / 60m, 2, MidpointRounding.AwayFromZero);

    private static int RequiredBreakMinutes(int workedMinutes)
    {
        foreach (var (after, required) in Thresholds)
        {
            if (workedMinutes > after)
            {
                return required;
            }
        }

        return 0;
    }
}
