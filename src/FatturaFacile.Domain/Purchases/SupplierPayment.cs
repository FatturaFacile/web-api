// <copyright file="SupplierPayment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Purchases;

/// <summary>
/// A payment made against a received document (table "supplier_payments"). Only the amount imputed to the supply counts
/// towards the paid total: a bank fee is a separate cost of the company and never reduces the debt.
/// </summary>
/// <param name="passiveInvoiceId">The document the payment settles.</param>
/// <param name="amount">The amount (not negative).</param>
/// <param name="paidAt">The payment date.</param>
/// <param name="type">The payment type.</param>
public sealed class SupplierPayment(Guid passiveInvoiceId, decimal amount, DateOnly paidAt, string type) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The type of a payment of the supply.
    /// </summary>
    public const string PaymentType = "payment";

    /// <summary>
    /// The type of a bank fee withheld on a payment.
    /// </summary>
    public const string BankFeeType = "bank_fee";

    /// <summary>
    /// The type of a cash discount (Skonto) earned by paying early.
    /// </summary>
    public const string CashDiscountType = "cash_discount";

    /// <summary>
    /// The type of the offset of a supplier credit note against an invoice, recorded on the invoice.
    /// </summary>
    public const string CreditOffsetType = "credit_offset";

    /// <summary>
    /// The type of the use of a supplier credit note, recorded on the credit note.
    /// </summary>
    public const string CreditUsedType = "credit_used";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the document the payment settles.
    /// </summary>
    public Guid PassiveInvoiceId { get; } = passiveInvoiceId;

    /// <summary>
    /// Gets the amount.
    /// </summary>
    public decimal Amount { get; } = amount >= 0
        ? amount
        : throw new ArgumentOutOfRangeException(nameof(amount), amount, "The amount cannot be negative.");

    /// <summary>
    /// Gets the payment date.
    /// </summary>
    public DateOnly PaidAt { get; } = paidAt;

    /// <summary>
    /// Gets the payment type.
    /// </summary>
    public string Type { get; } = CatalogText.Required(type, 50, nameof(type));

    /// <summary>
    /// Gets the payment reference.
    /// </summary>
    public string? Reference { get; private set; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets the bank statement line the payment was reconciled with (banking slice).
    /// </summary>
    public Guid? BankStatementLineId { get; private set; }

    /// <summary>
    /// Gets the currency of the payment.
    /// </summary>
    public string? Currency { get; private set; }

    /// <summary>
    /// Gets the document this payment offsets (a credit note consumed against an invoice).
    /// </summary>
    public Guid? OffsetPassiveInvoiceId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Links the payment to the bank statement line it was reconciled with.
    /// </summary>
    /// <param name="bankStatementLineId">The line, or <see langword="null"/>.</param>
    public void LinkStatementLine(Guid? bankStatementLineId) => BankStatementLineId = bankStatementLineId;

    /// <summary>
    /// Links the payment to the document it offsets (or is offset by).
    /// </summary>
    /// <param name="offsetPassiveInvoiceId">The other document, or <see langword="null"/>.</param>
    public void SetOffset(Guid? offsetPassiveInvoiceId) => OffsetPassiveInvoiceId = offsetPassiveInvoiceId;

    /// <summary>
    /// Sets the descriptive details of the payment.
    /// </summary>
    /// <param name="currency">The currency, or <see langword="null"/>.</param>
    /// <param name="reference">The reference, or <see langword="null"/>.</param>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    public void SetDetails(string? currency, string? reference, string? notes)
    {
        Currency = CatalogText.Optional(currency, 3, nameof(currency));
        Reference = CatalogText.Optional(reference, 255, nameof(reference));
        Notes = CatalogText.Optional(notes, int.MaxValue, nameof(notes));
    }
}
