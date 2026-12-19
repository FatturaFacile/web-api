// <copyright file="PublicJobDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>A published job opening as the careers page shows it, in one language.</summary>
public sealed record PublicJobDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the reference.</summary>
    public string Reference { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the requirements.</summary>
    public string? Requirements { get; init; }

    /// <summary>Gets the benefits.</summary>
    public string? Benefits { get; init; }

    /// <summary>Gets the name of the department.</summary>
    public string? DepartmentName { get; init; }

    /// <summary>Gets the place of work.</summary>
    public string LocationSite { get; init; } = string.Empty;

    /// <summary>Gets the employment type.</summary>
    public string EmploymentType { get; init; } = string.Empty;

    /// <summary>Gets the public salary range.</summary>
    public SalaryRangeDto? SalaryRangePublic { get; init; }

    /// <summary>Gets the language of the texts.</summary>
    public string Locale { get; init; } = string.Empty;

    /// <summary>Gets the languages the opening is published in.</summary>
    public IReadOnlyList<string> AvailableLocales { get; init; } = [];

    /// <summary>Gets the instant the opening was published.</summary>
    public DateTime? PublishedAt { get; init; }

    /// <summary>Gets the last day the opening is shown.</summary>
    public DateOnly? ClosesAt { get; init; }

    /// <summary>Gets the link of the opening on the careers page.</summary>
    public string ApplyUrl { get; init; } = string.Empty;
}
