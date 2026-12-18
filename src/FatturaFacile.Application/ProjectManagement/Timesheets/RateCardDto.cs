// <copyright file="RateCardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>An hourly cost and billing rate.</summary>
public sealed record RateCardDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the project, empty for a company rate.</summary>
    public Guid? ProjectId { get; init; }

    /// <summary>Gets the person, empty for a role rate.</summary>
    public Guid? UserId { get; init; }

    /// <summary>Gets the role.</summary>
    public string? Role { get; init; }

    /// <summary>Gets the hourly cost.</summary>
    public decimal CostRate { get; init; }

    /// <summary>Gets the hourly billing rate.</summary>
    public decimal BillRate { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the first day of validity.</summary>
    public DateOnly? ValidFrom { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public DateOnly? ValidTo { get; init; }
}
