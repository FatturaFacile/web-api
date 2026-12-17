// <copyright file="PersonResourceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Resources;

/// <summary>The rates and capacity of a person.</summary>
public sealed record PersonResourceDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the person.</summary>
    public Guid UserId { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the kind.</summary>
    public string ResourceType { get; init; } = string.Empty;

    /// <summary>Gets the internal cost per hour.</summary>
    public decimal InternalHourlyCost { get; init; }

    /// <summary>Gets the billed rate per hour.</summary>
    public decimal BillingHourlyRate { get; init; }

    /// <summary>Gets the weekly capacity.</summary>
    public decimal? WeeklyCapacityHours { get; init; }

    /// <summary>Gets a value indicating whether the person can be planned.</summary>
    public bool IsActive { get; init; }
}
