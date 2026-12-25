// <copyright file="DssFact.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>One counted ledger line in analytical form; amounts are debit minus credit.</summary>
public sealed record DssFact
{
    /// <summary>Gets the ledger line.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the journal entry.</summary>
    public Guid JournalEntryId { get; init; }

    /// <summary>Gets the account.</summary>
    public Guid AccountId { get; init; }

    /// <summary>Gets the account code.</summary>
    public string AccountCode { get; init; } = string.Empty;

    /// <summary>Gets the category.</summary>
    public DssCategory Category { get; init; }

    /// <summary>Gets the posting date.</summary>
    public DateOnly Date { get; init; }

    /// <summary>Gets the legal entity: the company of the entry, else the tenant.</summary>
    public Guid LegalEntityId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the customer or supplier.</summary>
    public Guid? CounterpartyId { get; init; }

    /// <summary>Gets a value indicating whether the line closes a year.</summary>
    public bool IsClosing { get; init; }

    /// <summary>Gets the transaction currency.</summary>
    public string TransactionCurrency { get; init; } = string.Empty;

    /// <summary>Gets the amount in the transaction currency.</summary>
    public decimal AmountTransaction { get; init; }

    /// <summary>Gets the functional currency of the legal entity.</summary>
    public string FunctionalCurrency { get; init; } = string.Empty;

    /// <summary>Gets the amount in the functional currency.</summary>
    public decimal AmountFunctional { get; init; }

    /// <summary>Gets the amount in the reporting currency, when a rate is known.</summary>
    public decimal? Amount { get; init; }
}
