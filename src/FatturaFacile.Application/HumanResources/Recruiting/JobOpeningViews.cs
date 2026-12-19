// <copyright file="JobOpeningViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Builds the views of job openings.</summary>
public static class JobOpeningViews
{
    /// <summary>Shows an opening to the staff.</summary>
    /// <param name="opening">The opening.</param>
    /// <param name="positionTitle">The title of the position.</param>
    /// <param name="departmentName">The name of the department.</param>
    /// <param name="applicationsCount">The number of applications.</param>
    /// <returns>The opening as the API shows it.</returns>
    public static JobOpeningDto OpeningOf(JobOpening opening, string? positionTitle, string? departmentName, int applicationsCount)
    {
        ArgumentNullException.ThrowIfNull(opening);
        return new JobOpeningDto
        {
            Id = opening.Id,
            Reference = opening.Reference,
            PositionId = opening.PositionId,
            PositionTitle = positionTitle,
            DepartmentId = opening.DepartmentId,
            DepartmentName = departmentName,
            LocationSite = opening.LocationSite,
            EmploymentType = opening.EmploymentType,
            OpeningsCount = opening.OpeningsCount,
            HiresCount = opening.HiresCount,
            SalaryRangePublic = SalaryOf(opening),
            Status = opening.Status,
            PublishedLanguages = JobOpeningTexts.Languages(opening.PublishedLanguages),
            Translations = JobOpeningTexts.Translations(opening.Translations),
            PublishedAt = opening.PublishedAt,
            ClosesAt = opening.ClosesAt,
            ClosedAt = opening.ClosedAt,
            ApplicationsCount = applicationsCount,
            CreatedAt = opening.CreatedAt,
            UpdatedAt = opening.UpdatedAt,
        };
    }

    /// <summary>Shows an opening on the careers page.</summary>
    /// <param name="opening">The opening.</param>
    /// <param name="locale">The language asked for, or <see langword="null"/>.</param>
    /// <param name="departmentName">The name of the department.</param>
    /// <param name="applyUrl">The link of the opening.</param>
    /// <returns>The public job.</returns>
    public static PublicJobDto PublicOf(JobOpening opening, string? locale, string? departmentName, string applyUrl)
    {
        ArgumentNullException.ThrowIfNull(opening);
        var (chosen, texts) = JobOpeningTexts.Localized(opening, locale);
        return new PublicJobDto
        {
            Id = opening.Id,
            Reference = opening.Reference,
            Title = texts.Title ?? opening.Reference,
            Description = texts.Description ?? string.Empty,
            Requirements = texts.Requirements,
            Benefits = texts.Benefits,
            DepartmentName = departmentName,
            LocationSite = opening.LocationSite,
            EmploymentType = opening.EmploymentType,
            SalaryRangePublic = SalaryOf(opening),
            Locale = chosen,
            AvailableLocales = JobOpeningTexts.Languages(opening.PublishedLanguages),
            PublishedAt = opening.PublishedAt,
            ClosesAt = opening.ClosesAt,
            ApplyUrl = applyUrl,
        };
    }

    /// <summary>Gets the public salary range of an opening.</summary>
    /// <param name="opening">The opening.</param>
    /// <returns>The range, or <see langword="null"/> when none is written.</returns>
    public static SalaryRangeDto? SalaryOf(JobOpening opening)
    {
        ArgumentNullException.ThrowIfNull(opening);
        return opening.SalaryMin is null && opening.SalaryMax is null ? null : RangeOf(opening);
    }

    private static SalaryRangeDto RangeOf(JobOpening opening)
    {
        var min = opening.SalaryMin is { } low ? Math.Round(low, 2, MidpointRounding.AwayFromZero) : (decimal?)null;
        var max = opening.SalaryMax is { } high ? Math.Round(high, 2, MidpointRounding.AwayFromZero) : (decimal?)null;
        var currency = string.IsNullOrEmpty(opening.SalaryCurrency) ? "EUR" : opening.SalaryCurrency;
        return new SalaryRangeDto { Min = min, Max = max, Currency = currency };
    }
}
