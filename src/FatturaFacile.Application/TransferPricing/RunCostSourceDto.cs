// <copyright file="RunCostSourceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>A cost of a run.</summary>
public sealed record RunCostSourceDto
{
    /// <summary>Gets the cost.</summary>
    public string? SourceReferenceId { get; init; }

    /// <summary>Gets the description.</summary>
    public string? SourceDescription { get; init; }

    /// <summary>Gets the posting date.</summary>
    public DateOnly? PostingDate { get; init; }

    /// <summary>Gets the ledger account.</summary>
    public string? AccountCode { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the treatment.</summary>
    public string Classification { get; init; } = string.Empty;

    /// <summary>Gets the treatment before the override.</summary>
    public string? OriginalClassification { get; init; }

    /// <summary>Gets the audit note.</summary>
    public string? OverrideNote { get; init; }

    /// <summary>Gets the amount.</summary>
    public string RawAmount { get; init; } = string.Empty;
}
