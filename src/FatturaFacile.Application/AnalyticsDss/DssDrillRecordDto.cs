// <copyright file="DssDrillRecordDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>One ledger record behind an indicator.</summary>
public sealed record DssDrillRecordDto
{
    /// <summary>Gets the ledger line.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the posting date.</summary>
    public DateOnly PostingDate { get; init; }

    /// <summary>Gets the account code.</summary>
    public string AccountCode { get; init; } = string.Empty;

    /// <summary>Gets the category.</summary>
    public string Category { get; init; } = string.Empty;

    /// <summary>Gets the customer or supplier.</summary>
    public DssCounterpartyDto? Counterparty { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the legal entity.</summary>
    public Guid LegalEntityId { get; init; }

    /// <summary>Gets the transaction currency.</summary>
    public string TransactionCurrency { get; init; } = string.Empty;

    /// <summary>Gets the amount in the transaction currency.</summary>
    public decimal AmountTransaction { get; init; }

    /// <summary>Gets the amount in the reporting currency.</summary>
    public decimal? AmountReporting { get; init; }

    /// <summary>Gets the source document.</summary>
    public required DssSourceDto Source { get; init; }

    /// <summary>Gets the links.</summary>
    public required DssRecordLinksDto Links { get; init; }
}
