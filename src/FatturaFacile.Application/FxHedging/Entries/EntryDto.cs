// <copyright file="EntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Entries;

/// <summary>An accounting entry generated for a derivative event.</summary>
public sealed record EntryDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the contract.</summary>
    public Guid ContractId { get; init; }

    /// <summary>Gets the allocation a settlement belongs to.</summary>
    public Guid? AllocationId { get; init; }

    /// <summary>Gets the valuation a revaluation belongs to.</summary>
    public Guid? ValuationId { get; init; }

    /// <summary>Gets the event: valuation, settlement or recycling.</summary>
    public string EventType { get; init; } = string.Empty;

    /// <summary>Gets the posting day.</summary>
    public DateOnly EntryDate { get; init; }

    /// <summary>Gets the accounting standard.</summary>
    public string Standard { get; init; } = string.Empty;

    /// <summary>Gets the jurisdiction.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<EntryLineDto> Lines { get; init; } = [];

    /// <summary>Gets the total of the debits.</summary>
    public decimal TotalAmount { get; init; }

    /// <summary>Gets the status: proposed or posted.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the journal entry the entry was posted as.</summary>
    public Guid? JournalEntryId { get; init; }

    /// <summary>Gets the posting time.</summary>
    public DateTime? PostedAt { get; init; }
}
