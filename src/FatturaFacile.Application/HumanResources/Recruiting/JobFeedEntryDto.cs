// <copyright file="JobFeedEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>One job of the JSON job feed.</summary>
public sealed record JobFeedEntryDto
{
    /// <summary>Gets the identifier of the opening.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the link of the opening.</summary>
    public string Url { get; init; } = string.Empty;

    /// <summary>Gets the link to apply.</summary>
    public string ApplyUrl { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the description as HTML.</summary>
    public string DescriptionHtml { get; init; } = string.Empty;

    /// <summary>Gets the language of the texts.</summary>
    public string Locale { get; init; } = string.Empty;

    /// <summary>Gets the name of the department.</summary>
    public string? Department { get; init; }

    /// <summary>Gets the place of work.</summary>
    public string Location { get; init; } = string.Empty;

    /// <summary>Gets the employment type.</summary>
    public string EmploymentType { get; init; } = string.Empty;

    /// <summary>Gets the public salary range.</summary>
    public SalaryRangeDto? SalaryRangePublic { get; init; }

    /// <summary>Gets the instant the opening was published, as ISO 8601.</summary>
    public string? PublishedAt { get; init; }

    /// <summary>Gets the last day the opening is shown.</summary>
    public string? ValidThrough { get; init; }
}
