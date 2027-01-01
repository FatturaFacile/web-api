// <copyright file="SmtpVendorRatingNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SupplierPortals;
using FatturaFacile.Infrastructure.Mail;

namespace FatturaFacile.Infrastructure.SupplierPortals;

/// <summary>Mails the rating downgrade notices to the buyers; a failed delivery never fails the stored rating.</summary>
/// <param name="transport">The mail server.</param>
/// <param name="texts">The texts.</param>
public sealed class SmtpVendorRatingNotifier(IMailTransport transport, MailTexts texts) : IVendorRatingNotifier
{
    /// <inheritdoc/>
    public Task NotifyAsync(VendorRatingDowngradeNotice notice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notice);
        return NotifyCoreAsync(notice, cancellationToken);
    }

    private async Task NotifyCoreAsync(VendorRatingDowngradeNotice notice, CancellationToken cancellationToken)
    {
        var values = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["name"] = notice.Name,
            ["supplier"] = notice.SupplierName,
            ["previous"] = notice.PreviousTier ?? "-",
            ["tier"] = notice.Tier,
            ["score"] = notice.Score ?? "-",
            ["link"] = texts.Link("/supplier-portal/vendor-rating/" + notice.SupplierId.ToString("D")),
        };
        var subject = await texts.GetAsync("vendor_rating_downgraded_subject", "Vendor rating dropped: :supplier", notice.Locale, values, cancellationToken).ConfigureAwait(false);
        var body = await texts.GetAsync("vendor_rating_downgraded_body", "Hello :name,\n\nthe vendor rating of :supplier changed from :previous to :tier (score :score).\n:link", notice.Locale, values, cancellationToken).ConfigureAwait(false);
        _ = await transport.TrySendAsync(new OutgoingMail(notice.Email, subject, body) { ToName = notice.Name }, cancellationToken).ConfigureAwait(false);
    }
}
