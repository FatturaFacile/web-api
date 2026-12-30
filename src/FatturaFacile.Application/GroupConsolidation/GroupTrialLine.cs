// <copyright file="GroupTrialLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>A row of a reporting package.</summary>
public sealed record GroupTrialLine
{
    /// <summary>Gets the source account.</summary>
    public required string AccountCode { get; init; }

    /// <summary>Gets the group account.</summary>
    public required string GroupCode { get; init; }

    /// <summary>Gets the nature.</summary>
    public required string Nature { get; init; }

    /// <summary>Gets the debit minus credit balance.</summary>
    public required decimal Balance { get; init; }

    /// <summary>Gets the opening balance.</summary>
    public decimal? Opening { get; init; }

    /// <summary>Gets the counterparty.</summary>
    public Guid? CounterpartyNodeId { get; init; }

    /// <summary>Gets the intercompany tag.</summary>
    public string? IcTag { get; init; }
}
