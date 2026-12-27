// <copyright file="PaymentReminder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// A payment reminder (dunning letter) of a sales invoice (Laravel "payment_reminders").
/// </summary>
/// <param name="invoiceId">The invoice that is chased.</param>
/// <param name="level">The escalation level: 1 gentle, 2 formal, 3 final.</param>
/// <param name="recipient">The address the reminder is written to.</param>
public sealed class PaymentReminder(Guid invoiceId, int level, string recipient) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The only channel of a reminder.
    /// </summary>
    public const string EmailChannel = "email";

    /// <summary>
    /// The status of a reminder that waits to be delivered.
    /// </summary>
    public const string QueuedStatus = "queued";

    /// <summary>
    /// The maximum length of the recipient.
    /// </summary>
    public const int RecipientMaxLength = 255;

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the print language of the document.</summary>
    public string? Locale { get; private set; }

    /// <summary>
    /// Gets the invoice that is chased.
    /// </summary>
    public Guid InvoiceId { get; } = invoiceId;

    /// <summary>
    /// Gets the escalation level.
    /// </summary>
    public int Level { get; } = level > 0 ? level : throw new ArgumentOutOfRangeException(nameof(level), level, "The level starts at one.");

    /// <summary>
    /// Gets the channel.
    /// </summary>
    public string Channel { get; } = EmailChannel;

    /// <summary>
    /// Gets the address the reminder is written to.
    /// </summary>
    public string Recipient { get; } = CatalogText.Required(recipient, RecipientMaxLength, nameof(recipient));

    /// <summary>
    /// Gets the outstanding amount of the invoice.
    /// </summary>
    public decimal AmountDue { get; private set; }

    /// <summary>
    /// Gets the dunning fee.
    /// </summary>
    public decimal DunningFee { get; private set; }

    /// <summary>
    /// Gets the yearly default interest rate.
    /// </summary>
    public decimal InterestRatePercent { get; private set; }

    /// <summary>
    /// Gets the default interest accrued so far.
    /// </summary>
    public decimal InterestAmount { get; private set; }

    /// <summary>
    /// Gets the amount claimed: outstanding amount, fee and interest.
    /// </summary>
    public decimal TotalClaimedAmount { get; private set; }

    /// <summary>
    /// Gets a value indicating whether a Swiss QR-bill goes with the reminder.
    /// </summary>
    public bool QrBillAttached { get; private set; }

    /// <summary>
    /// Gets the reference of that QR-bill.
    /// </summary>
    public string? QrReference { get; private set; }

    /// <summary>
    /// Gets the delivery status.
    /// </summary>
    public string Status { get; } = QueuedStatus;

    /// <summary>
    /// Gets why the delivery failed.
    /// </summary>
    public string? Error { get; }

    /// <summary>
    /// Gets when the reminder was delivered.
    /// </summary>
    public DateTime? SentAt { get; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Sets the print language of the document.</summary>
    /// <param name="locale">The locale code.</param>
    public void SetLocale(string? locale) => Locale = Catalog.CatalogText.Optional(locale, 10, nameof(locale));

    /// <summary>
    /// Records what the reminder claims; the total is the sum of the three amounts.
    /// </summary>
    /// <param name="amountDue">The outstanding amount.</param>
    /// <param name="dunningFee">The dunning fee.</param>
    /// <param name="interestRatePercent">The yearly default interest rate.</param>
    /// <param name="interestAmount">The default interest.</param>
    public void Claim(decimal amountDue, decimal dunningFee, decimal interestRatePercent, decimal interestAmount)
    {
        AmountDue = amountDue;
        DunningFee = dunningFee;
        InterestRatePercent = interestRatePercent;
        InterestAmount = interestAmount;
        TotalClaimedAmount = Math.Round(amountDue + dunningFee + interestAmount, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// Notes that a QR-bill goes with the reminder.
    /// </summary>
    /// <param name="reference">The payment reference, <see langword="null"/> for a slip without one.</param>
    public void AttachQrBill(string? reference)
    {
        QrBillAttached = true;
        QrReference = CatalogText.Optional(reference, Invoice.QrReferenceMaxLength, nameof(reference));
    }
}
