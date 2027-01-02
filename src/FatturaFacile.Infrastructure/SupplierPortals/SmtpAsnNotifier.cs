// <copyright file="SmtpAsnNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.SupplierPortals;
using FatturaFacile.Infrastructure.Mail;

namespace FatturaFacile.Infrastructure.SupplierPortals;

/// <summary>
/// Mails the announcement of a shipment in the language of the recipient.
/// </summary>
/// <param name="transport">The mail transport.</param>
/// <param name="texts">The translated mail texts.</param>
public sealed class SmtpAsnNotifier(IMailTransport transport, MailTexts texts) : IAsnNotifier
{
    /// <inheritdoc />
    public Task NotifyAsync(AsnNotice notice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notice);
        return NotifyCoreAsync(notice, cancellationToken);
    }

    private async Task NotifyCoreAsync(AsnNotice notice, CancellationToken cancellationToken)
    {
        var values = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["name"] = notice.Name,
            ["supplier"] = notice.SupplierName,
            ["asn"] = notice.AsnNumber,
            ["order"] = notice.OrderNumber,
            ["ddt"] = notice.DeliveryNote,
            ["date"] = notice.ExpectedArrival?.ToString("O", CultureInfo.InvariantCulture) ?? "-",
            ["link"] = texts.Link("/supplier-portal/order-collaboration/asns/" + notice.AsnId.ToString("D")),
        };
        var subject = await texts.GetAsync("asn_submitted_subject", "Shipment :asn announced by :supplier", notice.Locale, values, cancellationToken).ConfigureAwait(false);
        var body = await texts.GetAsync("asn_submitted_body", "Hello :name,\n\n:supplier announced the shipment :asn for order :order (delivery note :ddt, expected :date).\n:link", notice.Locale, values, cancellationToken).ConfigureAwait(false);
        _ = await transport.TrySendAsync(new OutgoingMail(notice.Email, subject, body) { ToName = notice.Name }, cancellationToken).ConfigureAwait(false);
    }
}
