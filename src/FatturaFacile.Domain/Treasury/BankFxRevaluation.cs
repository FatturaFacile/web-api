// <copyright file="BankFxRevaluation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// The unrealised exchange difference of a foreign currency bank account at a period end, table "fx_revaluations" (Laravel "FxRevaluation").
/// </summary>
public sealed class BankFxRevaluation : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BankFxRevaluation"/> class.
    /// </summary>
    /// <param name="bankAccountId">The bank account.</param>
    /// <param name="periodEndDate">The period end.</param>
    /// <param name="currency">The currency of the account.</param>
    public BankFxRevaluation(Guid bankAccountId, DateOnly periodEndDate, string currency)
    {
        BankAccountId = bankAccountId;
        PeriodEndDate = periodEndDate;
        Currency = CatalogText.Required(currency, 3, nameof(currency)).ToUpperInvariant();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BankFxRevaluation"/> class for the persistence layer.
    /// </summary>
    private BankFxRevaluation()
    {
        Currency = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the bank account.</summary>
    public Guid BankAccountId { get; }

    /// <summary>Gets the period end.</summary>
    public DateOnly PeriodEndDate { get; }

    /// <summary>Gets the currency of the account.</summary>
    public string Currency { get; }

    /// <summary>Gets the closing rate, units of the currency per unit of the accounting currency.</summary>
    public decimal ClosingRate { get; private set; }

    /// <summary>Gets the balance in the currency.</summary>
    public decimal ForeignAmount { get; private set; }

    /// <summary>Gets the book value in the accounting currency.</summary>
    public decimal BookValueBase { get; private set; }

    /// <summary>Gets the balance valued at the closing rate.</summary>
    public decimal RevaluedMarketBase { get; private set; }

    /// <summary>Gets the unrealised gain (positive) or loss (negative).</summary>
    public decimal UnrealizedGainLoss { get; private set; }

    /// <summary>Gets the journal entry of the difference, if any.</summary>
    public Guid? GlJournalEntryId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Records the valuation.</summary>
    /// <param name="closingRate">The closing rate.</param>
    /// <param name="foreignAmount">The balance in the currency.</param>
    /// <param name="bookValueBase">The book value.</param>
    /// <param name="revaluedMarketBase">The value at the closing rate.</param>
    public void Value(decimal closingRate, decimal foreignAmount, decimal bookValueBase, decimal revaluedMarketBase)
    {
        ClosingRate = closingRate;
        ForeignAmount = foreignAmount;
        BookValueBase = bookValueBase;
        RevaluedMarketBase = revaluedMarketBase;
        UnrealizedGainLoss = revaluedMarketBase - bookValueBase;
    }

    /// <summary>Links the journal entry of the difference.</summary>
    /// <param name="journalEntryId">The entry.</param>
    public void LinkJournal(Guid journalEntryId) => GlJournalEntryId = journalEntryId;
}
