// <copyright file="DunningStrategyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Dunning;

/// <summary>A dunning strategy with its ordered steps.</summary>
public sealed record DunningStrategyDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets a value indicating whether the strategy is the default one of the company.</summary>
    public bool IsDefault { get; init; }

    /// <summary>Gets a value indicating whether the strategy can be given to new cases.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the steps, in the order a case follows them.</summary>
    public IReadOnlyList<DunningStepDto> Steps { get; init; } = [];

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the time of the last change.</summary>
    public DateTime? UpdatedAt { get; init; }
}
