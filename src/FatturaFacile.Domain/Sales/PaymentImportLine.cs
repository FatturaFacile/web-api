// <copyright file="PaymentImportLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// A credit of a bank statement (table "payment_import_lines"): it stays unmatched until it is booked as a payment of an
/// invoice, by the import itself or by hand. The tenant is copied from the import.
/// </summary>
/// <param name="paymentImportId">The owning import.</param>
/// <param name="entryHash">The hash that recognises the same credit in another file.</param>
/// <param name="amount">The credited amount.</param>
/// <param name="currency">The ISO 4217 currency code.</param>
public sealed class PaymentImportLine(Guid paymentImportId, string entryHash, decimal amount, string currency) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The status of a credit that was not booked.
    /// </summary>
    public const string StatusUnmatched = "unmatched";

    /// <summary>
    /// The status of a credit booked as a payment.
    /// </summary>
    public const string StatusMatched = "matched";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the owning import.
    /// </summary>
    public Guid PaymentImportId { get; } = paymentImportId;

    /// <summary>
    /// Gets the invoice the credit was booked on.
    /// </summary>
    public Guid? InvoiceId { get; private set; }

    /// <summary>
    /// Gets the payment that books the credit.
    /// </summary>
    public Guid? PaymentId { get; private set; }

    /// <summary>
    /// Gets the hash that recognises the same credit in another file.
    /// </summary>
    public string EntryHash { get; } = CatalogText.Required(entryHash, 64, nameof(entryHash));

    /// <summary>
    /// Gets the booking date of the bank.
    /// </summary>
    public DateOnly? BookingDate { get; private set; }

    /// <summary>
    /// Gets the credited amount.
    /// </summary>
    public decimal Amount { get; } = amount;

    /// <summary>
    /// Gets the ISO 4217 currency code.
    /// </summary>
    public string Currency { get; } = CatalogText.Required(currency, 3, nameof(currency)).ToUpperInvariant();

    /// <summary>
    /// Gets the structured creditor reference (QR or SCOR), without spaces.
    /// </summary>
    public string? Reference { get; private set; }

    /// <summary>
    /// Gets the unstructured remittance text.
    /// </summary>
    public string? RemittanceInfo { get; private set; }

    /// <summary>
    /// Gets the name of the debtor.
    /// </summary>
    public string? DebtorName { get; private set; }

    /// <summary>
    /// Gets the status (unmatched or matched).
    /// </summary>
    public string Status { get; private set; } = StatusUnmatched;

    /// <summary>
    /// Gets the note that tells why the credit could not be booked.
    /// </summary>
    public string? Note { get; private set; }

    /// <summary>
    /// Gets the bank charges the bank kept out of the credit.
    /// </summary>
    public decimal FeeAmount { get; private set; }

    /// <summary>
    /// Gets the payment channel of the reference: qr, pvr, scor or other.
    /// </summary>
    public string? ReferenceType { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the credit was booked.
    /// </summary>
    public bool IsMatched => string.Equals(Status, StatusMatched, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the descriptive data of the credit.
    /// </summary>
    /// <param name="bookingDate">The booking date, or <see langword="null"/>.</param>
    /// <param name="reference">The structured reference, or <see langword="null"/>.</param>
    /// <param name="remittanceInfo">The remittance text, or <see langword="null"/>.</param>
    /// <param name="debtorName">The debtor name, or <see langword="null"/>.</param>
    /// <param name="feeAmount">The bank charges (not negative).</param>
    /// <param name="referenceType">The payment channel of the reference, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The fee is negative.</exception>
    public void SetDetails(DateOnly? bookingDate, string? reference, string? remittanceInfo, string? debtorName, decimal feeAmount, string? referenceType)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(feeAmount);
        BookingDate = bookingDate;
        Reference = CatalogText.Optional(reference, 255, nameof(reference));
        RemittanceInfo = CatalogText.Optional(remittanceInfo, 500, nameof(remittanceInfo));
        DebtorName = CatalogText.Optional(debtorName, 255, nameof(debtorName));
        FeeAmount = feeAmount;
        ReferenceType = CatalogText.Optional(referenceType, 20, nameof(referenceType));
    }

    /// <summary>
    /// Marks the credit as booked as a payment of an invoice.
    /// </summary>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="paymentId">The payment that books the credit.</param>
    public void Match(Guid invoiceId, Guid paymentId)
    {
        Status = StatusMatched;
        InvoiceId = invoiceId;
        PaymentId = paymentId;
        Note = null;
    }

    /// <summary>
    /// Records why the credit could not be booked.
    /// </summary>
    /// <param name="note">The note.</param>
    public void SetNote(string? note) => Note = CatalogText.Optional(note, int.MaxValue, nameof(note));
}
