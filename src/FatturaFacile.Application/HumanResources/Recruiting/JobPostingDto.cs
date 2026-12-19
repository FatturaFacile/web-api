// <copyright file="JobPostingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>A job posting.</summary>
public sealed record JobPostingDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the department.</summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>Gets the position the vacancy fills.</summary>
    public Guid? PositionId { get; init; }

    /// <summary>Gets the place of work.</summary>
    public string? Location { get; init; }

    /// <summary>Gets the employment type.</summary>
    public string EmploymentType { get; init; } = string.Empty;

    /// <summary>Gets the status: draft, open or closed.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the day the posting opens.</summary>
    public DateOnly? OpensOn { get; init; }

    /// <summary>Gets the day the posting closes.</summary>
    public DateOnly? ClosesOn { get; init; }

    /// <summary>Gets the instant the posting was created.</summary>
    public DateTime? CreatedAt { get; init; }
}
