// <copyright file="InvoicePayment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// A payment collected against a sales invoice (table "payments"). The ledger posting and the bank links are owned by the
/// general ledger and banking slices.
/// </summary>
/// <param name="invoiceId">The invoice that is paid.</param>
/// <param name="amount">The collected amount (greater than zero).</param>
/// <param name="paidAt">The day the amount was collected.</param>
public sealed class InvoicePayment(Guid invoiceId, decimal amount, DateOnly paidAt) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The type of an ordinary payment.
    /// </summary>
    public const string TypePayment = "payment";

    /// <summary>
    /// The type of a payment that books the fee the bank kept out of a credit.
    /// </summary>
    public const string TypeBankFee = "bank_fee";

    /// <summary>
    /// The maximum length of the payment method.
    /// </summary>
    public const int MethodMaxLength = 255;

    /// <summary>
    /// The maximum length of the reference.
    /// </summary>
    public const int ReferenceMaxLength = 100;

    /// <summary>
    /// The maximum length of the notes a request may send.
    /// </summary>
    public const int NotesMaxLength = 2000;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the invoice that is paid.
    /// </summary>
    public Guid InvoiceId { get; } = invoiceId;

    /// <summary>
    /// Gets the collected amount.
    /// </summary>
    public decimal Amount { get; } = amount > 0
        ? amount
        : throw new ArgumentOutOfRangeException(nameof(amount), amount, "The amount must be greater than zero.");

    /// <summary>
    /// Gets the day the amount was collected.
    /// </summary>
    public DateOnly PaidAt { get; } = paidAt;

    /// <summary>
    /// Gets the payment method (a code of the electronic invoice).
    /// </summary>
    public string? PaymentMethod { get; private set; }

    /// <summary>
    /// Gets the reference of the payment.
    /// </summary>
    public string? Reference { get; private set; }

    /// <summary>
    /// Gets the notes of the payment.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets the payment type.
    /// </summary>
    public string Type { get; private set; } = TypePayment;

    /// <summary>
    /// Gets the bank statement line that matched the payment (banking slice).
    /// </summary>
    public Guid? BankStatementLineId { get; private set; }

    /// <summary>
    /// Gets the bank account that received the payment: the ledger account that the receipt was debited to.
    /// </summary>
    public Guid? BankAccountId { get; private set; }

    /// <summary>
    /// Gets the ledger entry of the receipt, or <see langword="null"/> while it books nothing in the ledger.
    /// </summary>
    public Guid? JournalEntryId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the descriptive data of the payment.
    /// </summary>
    /// <param name="paymentMethod">The payment method code, or <see langword="null"/>.</param>
    /// <param name="reference">The reference, or <see langword="null"/>.</param>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    public void SetDetails(string? paymentMethod, string? reference, string? notes)
    {
        PaymentMethod = CatalogText.Optional(paymentMethod, MethodMaxLength, nameof(paymentMethod));
        Reference = CatalogText.Optional(reference, ReferenceMaxLength, nameof(reference));
        Notes = CatalogText.Optional(notes, int.MaxValue, nameof(notes));
    }

    /// <summary>
    /// Links the payment to the bank statement line that matched it.
    /// </summary>
    /// <param name="bankStatementLineId">The line, or <see langword="null"/>.</param>
    public void LinkStatementLine(Guid? bankStatementLineId) => BankStatementLineId = bankStatementLineId;

    /// <summary>
    /// Marks the payment as the fee the bank kept out of a credit.
    /// </summary>
    public void MarkAsBankFee() => Type = TypeBankFee;

    /// <summary>
    /// Records the bank account that received the payment.
    /// </summary>
    /// <param name="bankAccountId">The ledger account of the bank, or <see langword="null"/> when unknown.</param>
    public void SetBankAccount(Guid? bankAccountId) => BankAccountId = bankAccountId;

    /// <summary>
    /// Links the ledger entry that booked the receipt.
    /// </summary>
    /// <param name="journalEntryId">The entry, or <see langword="null"/> when nothing was booked.</param>
    public void LinkJournalEntry(Guid? journalEntryId) => JournalEntryId = journalEntryId;
}
