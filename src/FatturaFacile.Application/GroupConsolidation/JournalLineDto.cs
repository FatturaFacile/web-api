// <copyright file="JournalLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>A line of a consolidation journal.</summary>
public sealed record JournalLineDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the line number.</summary>
    public int LineNo { get; init; }

    /// <summary>Gets the group account.</summary>
    public string AccountCode { get; init; } = string.Empty;

    /// <summary>Gets the account name.</summary>
    public string AccountName { get; init; } = string.Empty;

    /// <summary>Gets the entity.</summary>
    public Guid? NodeId { get; init; }

    /// <summary>Gets the counterparty.</summary>
    public Guid? CounterpartyNodeId { get; init; }

    /// <summary>Gets the debit.</summary>
    public string Debit { get; init; } = string.Empty;

    /// <summary>Gets the credit.</summary>
    public string Credit { get; init; } = string.Empty;

    /// <summary>Gets the rate.</summary>
    public string? FxRate { get; init; }

    /// <summary>Gets the calculation.</summary>
    public string? Formula { get; init; }

    /// <summary>Gets the source.</summary>
    public string? SourceRef { get; init; }

    /// <summary>Gets a value indicating whether it books a difference.</summary>
    public bool IsVariance { get; init; }
}
