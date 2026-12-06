// <copyright file="JournalPostingLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// A line to post: the amounts in the transaction currency and the optional dimensions, partner, VAT and clearing data (Laravel line
/// array of "DoubleEntryPostingService").
/// </summary>
public sealed record JournalPostingLine
{
    /// <summary>
    /// Gets the account.
    /// </summary>
    public required Guid AccountId { get; init; }

    /// <summary>
    /// Gets the debit in the transaction currency.
    /// </summary>
    public decimal DebitAmount { get; init; }

    /// <summary>
    /// Gets the credit in the transaction currency.
    /// </summary>
    public decimal CreditAmount { get; init; }

    /// <summary>
    /// Gets the description of the line; the description of the journal when empty.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Gets the cost center.
    /// </summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>
    /// Gets the profit center.
    /// </summary>
    public Guid? ProfitCenterId { get; init; }

    /// <summary>
    /// Gets the project.
    /// </summary>
    public Guid? ProjectId { get; init; }

    /// <summary>
    /// Gets the partner type ("customer", "supplier" or "employee").
    /// </summary>
    public string? PartnerType { get; init; }

    /// <summary>
    /// Gets the partner.
    /// </summary>
    public Guid? PartnerId { get; init; }

    /// <summary>
    /// Gets the transaction currency; the accounting currency of the tenant when empty.
    /// </summary>
    public string? Currency { get; init; }

    /// <summary>
    /// Gets the exchange rate the caller states (accounting-currency units per unit of the line currency).
    /// </summary>
    public decimal? ExchangeRate { get; init; }

    /// <summary>
    /// Gets the VAT code.
    /// </summary>
    public Guid? VatCodeId { get; init; }

    /// <summary>
    /// Gets the VAT taxable base.
    /// </summary>
    public decimal VatBaseAmount { get; init; }

    /// <summary>
    /// Gets the VAT amount.
    /// </summary>
    public decimal VatTaxAmount { get; init; }

    /// <summary>
    /// Gets the VAT rate in percent.
    /// </summary>
    public decimal? VatRatePercent { get; init; }

    /// <summary>
    /// Gets the VAT treatment.
    /// </summary>
    public string? VatTreatment { get; init; }

    /// <summary>
    /// Gets a value indicating whether the line is already cleared.
    /// </summary>
    public bool IsCleared { get; init; }

    /// <summary>
    /// Gets the journal whose open item this line settles (a payment).
    /// </summary>
    public Guid? SettlesEntryId { get; init; }

    /// <summary>
    /// Gets the clearing reference.
    /// </summary>
    public string? ClearingReference { get; init; }

    /// <summary>
    /// Gets the due date of the open item the line creates; 30 days after the posting date when empty.
    /// </summary>
    public DateOnly? DueDate { get; init; }

    /// <summary>
    /// Gets the first day of the period of competence.
    /// </summary>
    public DateOnly? CompetenceStartDate { get; init; }

    /// <summary>
    /// Gets the last day of the period of competence.
    /// </summary>
    public DateOnly? CompetenceEndDate { get; init; }
}
