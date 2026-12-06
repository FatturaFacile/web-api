// <copyright file="JournalLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A line of a journal (Laravel "JournalLine", table "journal_lines"). The amounts are kept in the transaction currency
/// (<see cref="DebitAmount"/>, <see cref="CreditAmount"/>, <see cref="Currency"/>, <see cref="ExchangeRate"/>) and in the accounting
/// currency of the tenant (<see cref="FunctionalDebit"/>, <see cref="FunctionalCredit"/>), which is what every balance and report sums.
/// </summary>
/// <param name="journalEntryId">The journal.</param>
/// <param name="postingDate">The posting date of the journal.</param>
/// <param name="lineNumber">The number of the line in the journal, from 1.</param>
/// <param name="accountId">The account.</param>
/// <param name="description">The description.</param>
/// <param name="debitAmount">The debit in the transaction currency.</param>
/// <param name="creditAmount">The credit in the transaction currency.</param>
/// <param name="currency">The transaction currency.</param>
/// <param name="exchangeRate">The rate: accounting-currency units per unit of the transaction currency.</param>
/// <param name="functionalDebit">The debit in the accounting currency.</param>
/// <param name="functionalCredit">The credit in the accounting currency.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The columns of a journal line, bound by name by the persistence mapping.")]
public sealed class JournalLine(
    Guid journalEntryId,
    DateOnly postingDate,
    int lineNumber,
    Guid accountId,
    string description,
    decimal debitAmount,
    decimal creditAmount,
    string currency,
    decimal exchangeRate,
    decimal? functionalDebit,
    decimal? functionalCredit) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The scale of the amounts.
    /// </summary>
    public const int AmountDecimals = 4;

    /// <summary>
    /// The scale of the exchange rates.
    /// </summary>
    public const int RateDecimals = 6;

    /// <summary>
    /// The length of a currency code.
    /// </summary>
    public const int CurrencyLength = 3;

    /// <summary>
    /// The maximum length of a partner type, a VAT treatment and a clearing reference.
    /// </summary>
    public const int ReferenceMaxLength = 50;

    /// <summary>
    /// Gets the tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the journal of the line.
    /// </summary>
    public Guid JournalEntryId { get; } = journalEntryId;

    /// <summary>
    /// Gets the posting date of the journal.
    /// </summary>
    public DateOnly PostingDate { get; } = postingDate;

    /// <summary>
    /// Gets the number of the line in the journal.
    /// </summary>
    public int LineNumber { get; } = lineNumber;

    /// <summary>
    /// Gets the account of the line.
    /// </summary>
    public Guid AccountId { get; } = accountId;

    /// <summary>
    /// Gets the cost center.
    /// </summary>
    public Guid? CostCenterId { get; private set; }

    /// <summary>
    /// Gets the profit center.
    /// </summary>
    public Guid? ProfitCenterId { get; private set; }

    /// <summary>
    /// Gets the project.
    /// </summary>
    public Guid? ProjectId { get; private set; }

    /// <summary>
    /// Gets the type of the partner ("customer", "supplier" or "employee").
    /// </summary>
    public string? PartnerType { get; private set; }

    /// <summary>
    /// Gets the partner.
    /// </summary>
    public Guid? PartnerId { get; private set; }

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string Description { get; } = CatalogText.Required(description, JournalTypes.LineDescriptionMaxLength, nameof(description));

    /// <summary>
    /// Gets the debit in the transaction currency.
    /// </summary>
    public decimal DebitAmount { get; } = debitAmount;

    /// <summary>
    /// Gets the credit in the transaction currency.
    /// </summary>
    public decimal CreditAmount { get; } = creditAmount;

    /// <summary>
    /// Gets the transaction currency.
    /// </summary>
    public string Currency { get; } = CatalogText.Required(currency, CurrencyLength, nameof(currency)).ToUpperInvariant();

    /// <summary>
    /// Gets the exchange rate: accounting-currency units per unit of the transaction currency.
    /// </summary>
    public decimal ExchangeRate { get; } = exchangeRate;

    /// <summary>
    /// Gets the amount of the line in the accounting currency (the debit when there is one, the credit otherwise).
    /// </summary>
    public decimal AmountInFunctionalCurrency { get; } = (debitAmount > 0m ? functionalDebit : functionalCredit) ?? 0m;

    /// <summary>
    /// Gets the debit in the accounting currency.
    /// </summary>
    public decimal? FunctionalDebit { get; } = functionalDebit;

    /// <summary>
    /// Gets the credit in the accounting currency.
    /// </summary>
    public decimal? FunctionalCredit { get; } = functionalCredit;

    /// <summary>
    /// Gets the VAT code.
    /// </summary>
    public Guid? VatCodeId { get; private set; }

    /// <summary>
    /// Gets the VAT taxable base.
    /// </summary>
    public decimal VatBaseAmount { get; private set; }

    /// <summary>
    /// Gets the VAT amount.
    /// </summary>
    public decimal VatTaxAmount { get; private set; }

    /// <summary>
    /// Gets the VAT rate in percent.
    /// </summary>
    public decimal? VatRatePercent { get; private set; }

    /// <summary>
    /// Gets the VAT treatment.
    /// </summary>
    public string? VatTreatment { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the line is cleared (settled by another entry).
    /// </summary>
    public bool IsCleared { get; private set; }

    /// <summary>
    /// Gets the reference of the clearing: the entry the line settles or the reversal that cleared it.
    /// </summary>
    public string? ClearingReference { get; private set; }

    /// <summary>
    /// Gets the first day of the period the line belongs to.
    /// </summary>
    public DateOnly? CompetenceStartDate { get; private set; }

    /// <summary>
    /// Gets the last day of the period the line belongs to.
    /// </summary>
    public DateOnly? CompetenceEndDate { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the dimensions of the line.
    /// </summary>
    /// <param name="costCenterId">The cost center.</param>
    /// <param name="profitCenterId">The profit center.</param>
    /// <param name="projectId">The project.</param>
    public void Dimension(Guid? costCenterId, Guid? profitCenterId, Guid? projectId)
    {
        CostCenterId = costCenterId;
        ProfitCenterId = profitCenterId;
        ProjectId = projectId;
    }

    /// <summary>
    /// Sets the partner of the line.
    /// </summary>
    /// <param name="partnerType">The partner type.</param>
    /// <param name="partnerId">The partner.</param>
    public void Partner(string? partnerType, Guid? partnerId)
    {
        PartnerType = CatalogText.Optional(partnerType, ReferenceMaxLength, nameof(partnerType));
        PartnerId = partnerId;
    }

    /// <summary>
    /// Sets the VAT data of the line.
    /// </summary>
    /// <param name="vatCodeId">The VAT code.</param>
    /// <param name="baseAmount">The taxable base.</param>
    /// <param name="taxAmount">The VAT amount.</param>
    /// <param name="ratePercent">The rate.</param>
    /// <param name="treatment">The treatment.</param>
    public void Vat(Guid? vatCodeId, decimal baseAmount, decimal taxAmount, decimal? ratePercent, string? treatment)
    {
        VatCodeId = vatCodeId;
        VatBaseAmount = baseAmount;
        VatTaxAmount = taxAmount;
        VatRatePercent = ratePercent;
        VatTreatment = CatalogText.Optional(treatment, ReferenceMaxLength, nameof(treatment));
    }

    /// <summary>
    /// Sets the clearing of the line.
    /// </summary>
    /// <param name="isCleared">Whether the line is cleared.</param>
    /// <param name="reference">The clearing reference.</param>
    public void Clear(bool isCleared, string? reference)
    {
        IsCleared = isCleared;
        ClearingReference = CatalogText.Optional(reference, ReferenceMaxLength, nameof(reference));
    }

    /// <summary>
    /// Sets the period of competence of the line.
    /// </summary>
    /// <param name="start">The first day.</param>
    /// <param name="end">The last day.</param>
    public void Compete(DateOnly? start, DateOnly? end)
    {
        CompetenceStartDate = start;
        CompetenceEndDate = end;
    }

    /// <summary>
    /// Gets the debit of the line in the accounting currency: the functional debit, or the debit when the line has none.
    /// </summary>
    /// <returns>The debit.</returns>
    public decimal LedgerDebit() => FunctionalDebit ?? DebitAmount;

    /// <summary>
    /// Gets the credit of the line in the accounting currency: the functional credit, or the credit when the line has none.
    /// </summary>
    /// <returns>The credit.</returns>
    public decimal LedgerCredit() => FunctionalCredit ?? CreditAmount;
}
