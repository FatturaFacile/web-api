// <copyright file="SupplierSubledgerItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// An open item of the supplier subledger (table "supplier_ledger", Laravel "SupplierLedger"): a payable that a journal posted.
/// The table has a company column but, like in Laravel, the items are not scoped by company. The journal is a later slice, so
/// its identifier is not a foreign key yet.
/// </summary>
/// <param name="supplierId">The supplier.</param>
/// <param name="journalEntryId">The journal that posted the item.</param>
/// <param name="postingDate">The posting date.</param>
/// <param name="dueDate">The due date.</param>
/// <param name="originalAmount">The amount posted, which is also the amount still open at first.</param>
public sealed class SupplierSubledgerItem(
    Guid supplierId,
    Guid journalEntryId,
    DateOnly postingDate,
    DateOnly dueDate,
    decimal originalAmount) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the company the item belongs to, when known.
    /// </summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the supplier.
    /// </summary>
    public Guid SupplierId { get; } = supplierId;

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

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the company the item belongs to.
    /// </summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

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
