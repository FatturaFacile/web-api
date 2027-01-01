// <copyright file="SmtpRfqNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Infrastructure.Mail;

namespace FatturaFacile.Infrastructure.Procurement;

/// <summary>Mails the invited suppliers; a failed delivery never fails the operation on the RFQ, which is already stored.</summary>
/// <param name="transport">The mail server.</param>
/// <param name="texts">The texts.</param>
public sealed class SmtpRfqNotifier(IMailTransport transport, MailTexts texts) : IRfqNotifier
{
    /// <inheritdoc/>
    public Task NotifyAsync(RfqNotice notice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notice);
        return NotifyCoreAsync(notice, cancellationToken);
    }

    private static (string Key, string Subject, string Body) Text(RfqNoticeKind kind) => kind switch
    {
        RfqNoticeKind.Invitation => ("rfq_invitation", "Request for quotation :number from :company", "Hello :supplier,\n\n:company invites you to quote for \":title\" (:number) by :deadline.\n:link"),
        RfqNoticeKind.DeadlineExtended => ("rfq_extended", "New deadline for :number", "Hello :supplier,\n\nthe deadline of \":title\" (:number) is now :deadline."),
        RfqNoticeKind.Cancelled => ("rfq_cancelled", "Request for quotation :number cancelled", "Hello :supplier,\n\n:company cancelled \":title\" (:number). :reason"),
        RfqNoticeKind.Awarded => ("rfq_awarded", "Request for quotation :number awarded to you", "Hello :supplier,\n\n:company awarded you \":title\" (:number). Purchase orders: :orders"),
        RfqNoticeKind.Regret => ("rfq_regret", "Outcome of request for quotation :number", "Hello :supplier,\n\nthank you for your offer for \":title\" (:number). :company chose another supplier."),
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown notice."),
    };

    private async Task NotifyCoreAsync(RfqNotice notice, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(notice.Email))
        {
            return;
        }

        var values = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["supplier"] = notice.SupplierName,
            ["company"] = notice.BuyerCompany,
            ["number"] = notice.RfqNumber,
            ["title"] = notice.RfqTitle,
            ["deadline"] = notice.Deadline?.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture) ?? "-",
            ["reason"] = notice.Reason ?? string.Empty,
            ["orders"] = string.Join(", ", notice.PurchaseOrderNumbers),
            ["link"] = notice.Token is { } token ? texts.Link("/supplier-bid/" + Uri.EscapeDataString(token)) : string.Empty,
        };
        var (key, subjectFallback, bodyFallback) = Text(notice.Kind);
        var subject = await texts.GetAsync(key + "_subject", subjectFallback, notice.Locale, values, cancellationToken).ConfigureAwait(false);
        var body = await texts.GetAsync(key + "_body", bodyFallback, notice.Locale, values, cancellationToken).ConfigureAwait(false);
        _ = await transport.TrySendAsync(new OutgoingMail(notice.Email, subject, body) { ToName = notice.SupplierName }, cancellationToken).ConfigureAwait(false);
    }
}
