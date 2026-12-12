// <copyright file="BillDiscountList.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.BillsPortfolio;

/// <summary>
/// A presentation list (distinta) of effects to a bank.
/// </summary>
public sealed class BillDiscountList : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest list number.</summary>
    public const int NumberMaxLength = 24;

    /// <summary>Initializes a new instance of the <see cref="BillDiscountList"/> class.</summary>
    /// <param name="bankAccountId">The bank account of the company.</param>
    /// <param name="batchNumber">The progressive number of the company.</param>
    /// <param name="listNumber">The number by type and year.</param>
    /// <param name="listType">The list type.</param>
    /// <param name="currency">The currency of the effects.</param>
    public BillDiscountList(Guid bankAccountId, int batchNumber, string listNumber, string listType, string currency)
    {
        BankAccountId = bankAccountId;
        BatchNumber = batchNumber;
        ListNumber = CatalogText.Required(listNumber, NumberMaxLength, nameof(listNumber));
        ListType = CatalogText.Required(listType, 30, nameof(listType));
        Currency = CatalogText.Required(currency, 3, nameof(currency));
        Status = ListStatuses.Draft;
    }

    private BillDiscountList()
    {
        ListNumber = string.Empty;
        ListType = string.Empty;
        Currency = string.Empty;
        Status = string.Empty;
    }

    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the bank account of the company.</summary>
    public Guid BankAccountId { get; }

    /// <summary>Gets the progressive number.</summary>
    public int BatchNumber { get; }

    /// <summary>Gets the list number.</summary>
    public string ListNumber { get; }

    /// <summary>Gets the list type.</summary>
    public string ListType { get; }

    /// <summary>Gets the status.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the presentation date.</summary>
    public DateOnly PresentationDate { get; private set; }

    /// <summary>Gets the value date of a cheque deposit.</summary>
    public DateOnly? ValueDate { get; private set; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; }

    /// <summary>Gets the number of effects.</summary>
    public int EffectsCount { get; private set; }

    /// <summary>Gets the nominal of the effects.</summary>
    public decimal TotalNominalAmount { get; private set; }

    /// <summary>Gets the advance percentage.</summary>
    public decimal AdvancePercentage { get; private set; }

    /// <summary>Gets the discount rate.</summary>
    public decimal DiscountRatePercentage { get; private set; }

    /// <summary>Gets the value days.</summary>
    public int ValueDays { get; private set; }

    /// <summary>Gets the average bank days.</summary>
    public decimal AverageBankDays { get; private set; }

    /// <summary>Gets the commission percentage.</summary>
    public decimal CommissionPercentage { get; private set; }

    /// <summary>Gets the fixed commission per effect.</summary>
    public decimal CommissionFixedPerEffect { get; private set; }

    /// <summary>Gets the discount interest.</summary>
    public decimal DiscountInterestAmount { get; private set; }

    /// <summary>Gets the commissions.</summary>
    public decimal CollectionCommissionAmount { get; private set; }

    /// <summary>Gets the amount drawn on the castelletto.</summary>
    public decimal BankExposureAmount { get; private set; }

    /// <summary>Gets the net proceeds.</summary>
    public decimal NetProceedsAmount { get; private set; }

    /// <summary>Gets the date of the bank credit.</summary>
    public DateOnly? CreditedAt { get; private set; }

    /// <summary>Gets the closing date.</summary>
    public DateOnly? ClosedAt { get; private set; }

    /// <summary>Gets the ledger entry of the presentation.</summary>
    public Guid? PresentationJournalEntryId { get; private set; }

    /// <summary>Gets the ledger entry of the last settlement.</summary>
    public Guid? SettlementJournalEntryId { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <summary>Gets a value indicating whether the draft was deleted; the row stays so that its number is never reused.</summary>
    public bool Discarded { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Stores the terms and the figures of the draft.</summary>
    /// <param name="terms">The terms.</param>
    /// <param name="totals">The totals.</param>
    /// <param name="effects">The number of effects.</param>
    /// <param name="valueDate">The value date of a cheque deposit.</param>
    /// <param name="notes">The notes.</param>
    public void Price(ListTerms terms, ListTotals totals, int effects, DateOnly? valueDate, string? notes)
    {
        ArgumentNullException.ThrowIfNull(terms);
        ArgumentNullException.ThrowIfNull(totals);
        PresentationDate = terms.PresentationDate;
        DiscountRatePercentage = terms.DiscountRatePercentage;
        AdvancePercentage = terms.AdvancePercentage;
        ValueDays = terms.ValueDays;
        CommissionPercentage = terms.CommissionPercentage;
        CommissionFixedPerEffect = terms.CommissionFixedPerEffect;
        TotalNominalAmount = totals.Nominal;
        BankExposureAmount = totals.Exposure;
        DiscountInterestAmount = totals.Interest;
        CollectionCommissionAmount = totals.Commission;
        NetProceedsAmount = totals.Net;
        AverageBankDays = totals.AverageBankDays;
        EffectsCount = effects;
        ValueDate = valueDate;
        Notes = notes;
    }

    /// <summary>Marks the list as presented to the bank.</summary>
    /// <param name="journalEntryId">The ledger entry.</param>
    public void Present(Guid? journalEntryId)
    {
        Status = ListStatuses.Presented;
        PresentationJournalEntryId = journalEntryId;
    }

    /// <summary>Records the bank credit.</summary>
    /// <param name="date">The date.</param>
    public void Credit(DateOnly date)
    {
        Status = ListStatuses.Credited;
        CreditedAt = date;
    }

    /// <summary>Records a settlement; a deposit that was not credited is credited on that day.</summary>
    /// <param name="journalEntryId">The ledger entry.</param>
    /// <param name="date">The date.</param>
    public void Settle(Guid? journalEntryId, DateOnly date)
    {
        SettlementJournalEntryId = journalEntryId;
        if (string.Equals(ListType, ListTypes.CheckDeposit, StringComparison.Ordinal))
        {
            CreditedAt ??= date;
        }
    }

    /// <summary>Closes the list.</summary>
    /// <param name="date">The date.</param>
    public void Close(DateOnly date)
    {
        Status = ListStatuses.Closed;
        ClosedAt = date;
    }

    /// <summary>Deletes the draft.</summary>
    public void Discard() => Discarded = true;
}
