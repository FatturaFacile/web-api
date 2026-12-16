// <copyright file="LedgerEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Ledger;

/// <summary>A posting of the analytical ledger (Laravel "LedgerEntryResource").</summary>
public sealed record LedgerEntryDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the posting date.</summary>
    public DateOnly PostingDate { get; init; }

    /// <summary>Gets the fiscal year.</summary>
    public int FiscalYear { get; init; }

    /// <summary>Gets the fiscal month.</summary>
    public int FiscalMonth { get; init; }

    /// <summary>Gets the source.</summary>
    public string SourceType { get; init; } = string.Empty;

    /// <summary>Gets the source document.</summary>
    public Guid? SourceId { get; init; }

    /// <summary>Gets the account code.</summary>
    public string? AccountCode { get; init; }

    /// <summary>Gets the nature.</summary>
    public string NatureType { get; init; } = string.Empty;

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the job.</summary>
    public Guid? JobId { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid? ProductId { get; init; }

    /// <summary>Gets the product family.</summary>
    public Guid? ProductFamilyId { get; init; }

    /// <summary>Gets the customer.</summary>
    public Guid? CustomerId { get; init; }

    /// <summary>Gets the sales agent.</summary>
    public Guid? SalesAgentId { get; init; }

    /// <summary>Gets the amount.</summary>
    public decimal Amount { get; init; }

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets a value indicating whether an allocation run has taken the posting.</summary>
    public bool IsAllocated { get; init; }

    /// <summary>Gets the allocation run.</summary>
    public Guid? AllocationRunId { get; init; }
}
