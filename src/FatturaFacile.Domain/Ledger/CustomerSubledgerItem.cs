// <copyright file="CustomerSubledgerItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// An open item of the customer subledger (table "customer_ledger", Laravel "CustomerLedger"): a receivable that a journal
/// posted, with its due date, open amount and dunning state. The journal is a later slice, so its identifier is not a foreign
/// key yet.
/// </summary>
/// <param name="customerId">The customer.</param>
/// <param name="journalEntryId">The journal that posted the item.</param>
/// <param name="postingDate">The posting date.</param>
/// <param name="dueDate">The due date.</param>
/// <param name="originalAmount">The amount posted, which is also the amount still open at first.</param>
public sealed class CustomerSubledgerItem(
    Guid customerId,
    Guid journalEntryId,
    DateOnly postingDate,
    DateOnly dueDate,
    decimal originalAmount) : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the customer.
    /// </summary>
    public Guid CustomerId { get; } = customerId;

    /// <summary>
    /// Gets the journal that posted the item.
    /// </summary>
    public Guid JournalEntryId { get; } = journalEntryId;

    /// <summary>
    /// Gets the posting date.
    /// </summary>
    public DateOnly PostingDate { get; } = postingDate;

    /// <summary>
    /// Gets the due date.
    /// </summary>
    public DateOnly DueDate { get; } = dueDate;

    /// <summary>
    /// Gets the amount posted.
    /// </summary>
    public decimal OriginalAmount { get; } = originalAmount;

    /// <summary>
    /// Gets the amount still open.
    /// </summary>
    public decimal OpenAmount { get; private set; } = originalAmount;

    /// <summary>
    /// Gets the ISO currency code.
    /// </summary>
    public string Currency { get; private set; } = SubledgerStatuses.DefaultCurrency;

    /// <summary>
    /// Gets the status.
    /// </summary>
    public string Status { get; private set; } = SubledgerStatuses.Open;

    /// <summary>
    /// Gets the dunning level reached.
    /// </summary>
    public int DunningLevel { get; private set; }

    /// <summary>
    /// Gets the date of the last dunning, when any.
    /// </summary>
    public DateOnly? LastDunningDate { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Records a dunning.
    /// </summary>
    /// <param name="level">The dunning level reached.</param>
    /// <param name="date">The date of the dunning.</param>
    /// <exception cref="ArgumentOutOfRangeException">The level is negative.</exception>
    public void RecordDunning(int level, DateOnly date)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(level);
        DunningLevel = level;
        LastDunningDate = date;
    }

    /// <summary>
    /// Sets the currency of the item.
    /// </summary>
    /// <param name="currency">The ISO currency code.</param>
    /// <exception cref="ArgumentOutOfRangeException">The code is not three letters long.</exception>
    public void UseCurrency(string currency)
    {
        var code = CatalogText.Required(currency, SubledgerStatuses.CurrencyLength, nameof(currency)).ToUpperInvariant();
        Currency = code.Length == SubledgerStatuses.CurrencyLength
            ? code
            : throw new ArgumentOutOfRangeException(nameof(currency), code.Length, "The currency is a three-letter code.");
    }

    /// <summary>
    /// Records the settlement state of the item.
    /// </summary>
    /// <param name="openAmount">The amount still open.</param>
    /// <param name="status">The status.</param>
    public void Settle(decimal openAmount, string status)
    {
        OpenAmount = openAmount;
        Status = CatalogText.Required(status, SubledgerStatuses.MaxLength, nameof(status));
    }
}
