// <copyright file="AllocationRecipientDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>A recipient of a rule.</summary>
public sealed record AllocationRecipientDto
{
    /// <summary>Gets the type: "cost_center" or "job".</summary>
    public string Type { get; init; } = string.Empty;

    /// <summary>Gets the recipient.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the weight.</summary>
    public decimal? Weight { get; init; }
}
