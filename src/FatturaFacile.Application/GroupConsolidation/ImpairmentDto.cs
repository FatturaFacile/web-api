// <copyright file="ImpairmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>A recorded write-down of a goodwill.</summary>
public sealed record ImpairmentDto
{
    /// <summary>Gets the schedule row.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the entity.</summary>
    public Guid NodeId { get; init; }

    /// <summary>Gets the fiscal year.</summary>
    public int FiscalYear { get; init; }

    /// <summary>Gets the write-down.</summary>
    public string Impairment { get; init; } = string.Empty;

    /// <summary>Gets the reason.</summary>
    public string? ImpairmentReason { get; init; }
}
