// <copyright file="TimeProfileViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.TimeProfiles;

/// <summary>Builds the views of the time profiles and the values written to the history.</summary>
public static class TimeProfileViews
{
    /// <summary>Builds the view of a profile.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="profile">The profile, or null when none was saved (the defaults are shown).</param>
    /// <returns>The view.</returns>
    public static TimeProfileDto View(Guid userId, TimeProfile? profile)
    {
        var shown = profile ?? new TimeProfile { UserId = userId };
        return new TimeProfileDto
        {
            EmployeeId = userId,
            IsConfigured = profile is not null,
            Mode = shown.Mode,
            Jurisdiction = shown.Jurisdiction,
            AgreementDate = shown.AgreementDate,
            AgreementValidFrom = shown.AgreementValidFrom,
            AgreementValidTo = shown.AgreementValidTo,
            AgreementBasis = shown.AgreementBasis,
            AutonomyPercent = shown.AutonomyPercent,
            CollectiveAgreementReference = shown.CollectiveAgreementReference,
            SalaryThresholdMet = shown.AnnualGrossSalaryProtected is not null,
            LegalMaxWeeklyHours = shown.LegalMaxWeeklyHours,
            WeeklyHours = shown.WeeklyHours,
            WorkDaysPerWeek = shown.WorkDaysPerWeek,
            HireDate = shown.HireDate,
            TerminationDate = shown.TerminationDate,
            Canton = shown.Canton,
            IsRegularNightWorker = shown.IsRegularNightWorker,
        };
    }

    /// <summary>Reads the values of a profile for the history: the salary itself is never written, only whether it is on file.</summary>
    /// <param name="profile">The profile.</param>
    /// <returns>The values.</returns>
    public static IReadOnlyDictionary<string, object?> AuditValues(TimeProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["mode"] = profile.Mode,
            ["jurisdiction"] = profile.Jurisdiction,
            ["agreement_date"] = Day(profile.AgreementDate),
            ["agreement_valid_from"] = Day(profile.AgreementValidFrom),
            ["agreement_valid_to"] = Day(profile.AgreementValidTo),
            ["agreement_basis"] = profile.AgreementBasis,
            ["autonomy_percent"] = profile.AutonomyPercent,
            ["collective_agreement_reference"] = profile.CollectiveAgreementReference,
            ["salary_threshold_met"] = profile.AnnualGrossSalaryProtected is not null,
            ["legal_max_weekly_hours"] = profile.LegalMaxWeeklyHours,
            ["weekly_hours"] = profile.WeeklyHours.ToString("0.00", CultureInfo.InvariantCulture),
            ["work_days_per_week"] = profile.WorkDaysPerWeek,
            ["hire_date"] = Day(profile.HireDate),
            ["termination_date"] = Day(profile.TerminationDate),
            ["canton"] = profile.Canton,
        };
    }

    private static string? Day(DateOnly? date) => date?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
