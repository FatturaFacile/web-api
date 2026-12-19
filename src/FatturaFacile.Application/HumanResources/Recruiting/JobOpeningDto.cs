// <copyright file="JobOpeningDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>A job opening with its position, department and application count.</summary>
public sealed record JobOpeningDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the reference.</summary>
    public string Reference { get; init; } = string.Empty;

    /// <summary>Gets the position the opening fills.</summary>
    public Guid PositionId { get; init; }

    /// <summary>Gets the title of the position.</summary>
    public string? PositionTitle { get; init; }

    /// <summary>Gets the department.</summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>Gets the name of the department.</summary>
    public string? DepartmentName { get; init; }

    /// <summary>Gets the place of work.</summary>
    public string LocationSite { get; init; } = string.Empty;

    /// <summary>Gets the employment type.</summary>
    public string EmploymentType { get; init; } = string.Empty;

    /// <summary>Gets the seats to fill.</summary>
    public int OpeningsCount { get; init; }

    /// <summary>Gets the seats filled so far.</summary>
    public int HiresCount { get; init; }

    /// <summary>Gets the public salary range.</summary>
    public SalaryRangeDto? SalaryRangePublic { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the languages the opening is published in.</summary>
    public IReadOnlyList<string> PublishedLanguages { get; init; } = [];

    /// <summary>Gets the texts by locale.</summary>
    public IReadOnlyDictionary<string, JobOpeningTranslation> Translations { get; init; } = new Dictionary<string, JobOpeningTranslation>(StringComparer.Ordinal);

    /// <summary>Gets the instant the opening was first published.</summary>
    public DateTime? PublishedAt { get; init; }

    /// <summary>Gets the last day the opening is shown.</summary>
    public DateOnly? ClosesAt { get; init; }

    /// <summary>Gets the instant the opening was closed.</summary>
    public DateTime? ClosedAt { get; init; }

    /// <summary>Gets the number of applications.</summary>
    public int ApplicationsCount { get; init; }

    /// <summary>Gets the instant the opening was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the instant the opening was last changed.</summary>
    public DateTime? UpdatedAt { get; init; }
}
