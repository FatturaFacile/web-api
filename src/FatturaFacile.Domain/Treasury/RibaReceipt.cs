// <copyright file="RibaReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// One Ri.Ba. receipt: the collection of an amount of a customer invoice at a due date, table "riba_receipts" (Laravel "RibaReceipt"). It is
/// pending in a draft batch, presented once the file is exported, and ends paid or unpaid (insoluto).
/// </summary>
public sealed class RibaReceipt : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest debtor name or address.</summary>
    public const int TextMaxLength = 255;

    /// <summary>The longest unpaid reason.</summary>
    public const int UnpaidReasonMaxLength = 255;

    /// <summary>
    /// Initializes a new instance of the <see cref="RibaReceipt"/> class, pending.
    /// </summary>
    /// <param name="presentationId">The presentation the receipt belongs to.</param>
    /// <param name="paymentBatchId">The payment batch.</param>
    /// <param name="paymentLineId">The payment line that mirrors the receipt.</param>
    /// <param name="invoiceId">The customer invoice the receipt collects.</param>
    /// <param name="receiptNumber">The position in the batch, from 1.</param>
    /// <param name="dueDate">The due date.</param>
    /// <param name="amount">The amount.</param>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The columns of the record, as the Laravel table holds them.")]
    public RibaReceipt(Guid presentationId, Guid paymentBatchId, Guid paymentLineId, Guid invoiceId, int receiptNumber, DateOnly dueDate, decimal amount)
    {
        RibaPresentationId = presentationId;
        PaymentBatchId = paymentBatchId;
        PaymentLineId = paymentLineId;
        InvoiceId = invoiceId;
        ReceiptNumber = receiptNumber;
        DueDate = dueDate;
        Amount = amount;
        DebtorName = string.Empty;
        DebtorTaxCode = string.Empty;
        DebtorAddress = string.Empty;
        DebtorPostalCode = string.Empty;
        DebtorCity = string.Empty;
        DebtorAbi = string.Empty;
        DebtorCab = string.Empty;
        Status = RibaReceiptStatuses.Pending;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="RibaReceipt"/> class for the persistence layer.
    /// </summary>
    private RibaReceipt()
    {
        DebtorName = string.Empty;
        DebtorTaxCode = string.Empty;
        DebtorAddress = string.Empty;
        DebtorPostalCode = string.Empty;
        DebtorCity = string.Empty;
        DebtorAbi = string.Empty;
        DebtorCab = string.Empty;
        Status = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the presentation the receipt belongs to.</summary>
    public Guid RibaPresentationId { get; }

    /// <summary>Gets the payment batch.</summary>
    public Guid PaymentBatchId { get; }

    /// <summary>Gets the payment line that mirrors the receipt.</summary>
    public Guid PaymentLineId { get; }

    /// <summary>Gets the customer invoice the receipt collects.</summary>
    public Guid InvoiceId { get; }

    /// <summary>Gets the collection recorded on the invoice, while the receipt is paid.</summary>
    public Guid? PaymentId { get; private set; }

    /// <summary>Gets the position in the batch, from 1.</summary>
    public int ReceiptNumber { get; }

    /// <summary>Gets the due date.</summary>
    public DateOnly DueDate { get; }

    /// <summary>Gets the amount.</summary>
    public decimal Amount { get; }

    /// <summary>Gets the name of the debtor.</summary>
    public string DebtorName { get; private set; }

    /// <summary>Gets the tax code of the debtor.</summary>
    public string DebtorTaxCode { get; private set; }

    /// <summary>Gets the address of the debtor.</summary>
    public string DebtorAddress { get; private set; }

    /// <summary>Gets the postal code of the debtor.</summary>
    public string DebtorPostalCode { get; private set; }

    /// <summary>Gets the city of the debtor.</summary>
    public string DebtorCity { get; private set; }

    /// <summary>Gets the ABI of the bank of the debtor.</summary>
    public string DebtorAbi { get; private set; }

    /// <summary>Gets the CAB of the bank of the debtor.</summary>
    public string DebtorCab { get; private set; }

    /// <summary>Gets the status, see <see cref="RibaReceiptStatuses"/>.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the day the bank reported the receipt unpaid.</summary>
    public DateOnly? UnpaidAt { get; private set; }

    /// <summary>Gets the reason of the insoluto.</summary>
    public string? UnpaidReason { get; private set; }

    /// <summary>Gets the commission the bank charged on the insoluto.</summary>
    public decimal? UnpaidFee { get; private set; }

    /// <summary>Gets a value indicating whether the receipt still expects to collect (pending or presented).</summary>
    public bool IsOpen => string.Equals(Status, RibaReceiptStatuses.Pending, StringComparison.Ordinal) || string.Equals(Status, RibaReceiptStatuses.Presented, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the debtor of the receipt.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <param name="taxCode">The tax code.</param>
    /// <param name="address">The street and number.</param>
    /// <param name="postalCode">The postal code.</param>
    /// <param name="city">The city and province.</param>
    /// <param name="abi">The ABI of the bank of the debtor (five digits).</param>
    /// <param name="cab">The CAB of the bank of the debtor (five digits).</param>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The columns of the record, as the Laravel table holds them.")]
    public void SetDebtor(string name, string taxCode, string address, string postalCode, string city, string abi, string cab)
    {
        DebtorName = CatalogText.Required(name, TextMaxLength, nameof(name));
        DebtorTaxCode = CatalogText.Required(taxCode, 16, nameof(taxCode));
        DebtorAddress = CatalogText.Required(address, TextMaxLength, nameof(address));
        DebtorPostalCode = CatalogText.Required(postalCode, 5, nameof(postalCode));
        DebtorCity = CatalogText.Required(city, 100, nameof(city));
        DebtorAbi = CatalogText.Required(abi, 5, nameof(abi));
        DebtorCab = CatalogText.Required(cab, 5, nameof(cab));
    }

    /// <summary>
    /// Records that the file with the receipt was exported for the bank.
    /// </summary>
    public void Present() => Status = RibaReceiptStatuses.Presented;

    /// <summary>
    /// Records the collection.
    /// </summary>
    /// <param name="paymentId">The payment recorded on the invoice.</param>
    public void MarkPaid(Guid paymentId)
    {
        Status = RibaReceiptStatuses.Paid;
        PaymentId = paymentId;
    }

    /// <summary>
    /// Records the insoluto: the collection, if any, is undone.
    /// </summary>
    /// <param name="at">The day of the insoluto.</param>
    /// <param name="reason">The reason.</param>
    /// <param name="fee">The commission the bank charged, if any.</param>
    public void MarkUnpaid(DateOnly at, string reason, decimal? fee)
    {
        Status = RibaReceiptStatuses.Unpaid;
        PaymentId = null;
        UnpaidAt = at;
        UnpaidReason = CatalogText.Required(reason, UnpaidReasonMaxLength, nameof(reason));
        UnpaidFee = fee;
    }
}
