// <copyright file="PagoPaPaymentNotice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// A pagoPA payment notice ("avviso di pagamento") issued for a receivable: the debtor pays it at any PSP, bank, post office or CBILL
/// channel with the notice code or the QR code, table "pagopa_payment_notices" (Laravel "PagoPaPaymentNotice").
/// </summary>
public sealed class PagoPaPaymentNotice : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest reference type.</summary>
    public const int ReferenceTypeMaxLength = 100;

    /// <summary>The longest debtor name.</summary>
    public const int DebtorNameMaxLength = 150;

    /// <summary>The longest causale.</summary>
    public const int CausaleMaxLength = 140;

    /// <summary>The shortest fiscal code of a debtor.</summary>
    public const int DebtorFiscalCodeMinLength = 11;

    /// <summary>The longest fiscal code of a debtor.</summary>
    public const int DebtorFiscalCodeMaxLength = 16;

    /// <summary>The length of the IUV.</summary>
    public const int IuvLength = 13;

    /// <summary>The length of the notice code.</summary>
    public const int NoticeCodeLength = 18;

    /// <summary>The length of the fiscal code of the creditor.</summary>
    public const int CreditorFiscalCodeLength = 11;

    /// <summary>
    /// Initializes a new instance of the <see cref="PagoPaPaymentNotice"/> class, pending.
    /// </summary>
    /// <param name="debtorName">The debtor.</param>
    /// <param name="amount">The amount to pay.</param>
    /// <param name="currency">The ISO 4217 currency.</param>
    /// <param name="dueDate">The due date.</param>
    /// <param name="causale">The reason of the payment.</param>
    /// <param name="iuv">The unique payment identifier.</param>
    /// <param name="noticeCode">The notice code.</param>
    /// <param name="creditorFiscalCode">The fiscal code of the creditor.</param>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The columns of the record, as the Laravel table holds them.")]
    public PagoPaPaymentNotice(string debtorName, decimal amount, string currency, DateOnly dueDate, string causale, string iuv, string noticeCode, string creditorFiscalCode)
    {
        DebtorName = CatalogText.Required(debtorName, DebtorNameMaxLength, nameof(debtorName));
        Amount = amount;
        Currency = CatalogText.Required(currency, 3, nameof(currency)).ToUpperInvariant();
        DueDate = dueDate;
        Causale = CatalogText.Required(causale, CausaleMaxLength, nameof(causale));
        Iuv = CatalogText.Required(iuv, IuvLength, nameof(iuv));
        NoticeCode = CatalogText.Required(noticeCode, NoticeCodeLength, nameof(noticeCode));
        CreditorFiscalCode = CatalogText.Required(creditorFiscalCode, CreditorFiscalCodeLength, nameof(creditorFiscalCode));
        Status = PagoPaNoticeStatuses.Pending;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PagoPaPaymentNotice"/> class for the persistence layer.
    /// </summary>
    private PagoPaPaymentNotice()
    {
        DebtorName = string.Empty;
        Currency = string.Empty;
        Causale = string.Empty;
        Iuv = string.Empty;
        NoticeCode = string.Empty;
        CreditorFiscalCode = string.Empty;
        Status = PagoPaNoticeStatuses.Pending;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the invoice the notice is issued for, if any.
    /// </summary>
    public Guid? InvoiceId { get; private set; }

    /// <summary>
    /// Gets the type of the other record the notice is issued for, if any.
    /// </summary>
    public string? ReferenceType { get; private set; }

    /// <summary>
    /// Gets the other record the notice is issued for, if any.
    /// </summary>
    public Guid? ReferenceId { get; private set; }

    /// <summary>
    /// Gets the debtor.
    /// </summary>
    public string DebtorName { get; }

    /// <summary>
    /// Gets the fiscal code of the debtor, if known.
    /// </summary>
    public string? DebtorFiscalCode { get; private set; }

    /// <summary>
    /// Gets the amount to pay.
    /// </summary>
    public decimal Amount { get; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; }

    /// <summary>
    /// Gets the due date.
    /// </summary>
    public DateOnly DueDate { get; }

    /// <summary>
    /// Gets the reason of the payment.
    /// </summary>
    public string Causale { get; }

    /// <summary>
    /// Gets the unique payment identifier (IUV), 13 digits.
    /// </summary>
    public string Iuv { get; }

    /// <summary>
    /// Gets the notice code ("numero avviso"), 18 digits.
    /// </summary>
    public string NoticeCode { get; }

    /// <summary>
    /// Gets the fiscal code of the creditor, 11 digits.
    /// </summary>
    public string CreditorFiscalCode { get; }

    /// <summary>
    /// Gets the status, one of <see cref="PagoPaNoticeStatuses"/>.
    /// </summary>
    public string Status { get; private set; }

    /// <summary>
    /// Gets the moment the notice was paid, or <see langword="null"/> while it is not.
    /// </summary>
    public DateTime? PaidAt { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the notice still awaits the payment.
    /// </summary>
    public bool IsPending => string.Equals(Status, PagoPaNoticeStatuses.Pending, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Links the notice to the receivable it is issued for.
    /// </summary>
    /// <param name="invoiceId">The invoice, if any.</param>
    /// <param name="referenceType">The type of the other record, if any.</param>
    /// <param name="referenceId">The other record, if any.</param>
    /// <param name="debtorFiscalCode">The fiscal code of the debtor, if known.</param>
    public void Link(Guid? invoiceId, string? referenceType, Guid? referenceId, string? debtorFiscalCode)
    {
        InvoiceId = invoiceId;
        ReferenceType = CatalogText.Optional(referenceType, ReferenceTypeMaxLength, nameof(referenceType));
        ReferenceId = referenceId;
        DebtorFiscalCode = CatalogText.Optional(debtorFiscalCode, DebtorFiscalCodeMaxLength, nameof(debtorFiscalCode));
    }

    /// <summary>
    /// Cancels the notice.
    /// </summary>
    public void Cancel() => Status = PagoPaNoticeStatuses.Cancelled;

    /// <summary>
    /// Records the payment of the notice.
    /// </summary>
    /// <param name="at">The moment of the payment.</param>
    public void MarkPaid(DateTime at)
    {
        Status = PagoPaNoticeStatuses.Paid;
        PaidAt = at;
    }
}
