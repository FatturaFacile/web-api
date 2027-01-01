// <copyright file="SmtpPortalMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Infrastructure.Mail;

namespace FatturaFacile.Infrastructure.Portal;

/// <summary>
/// Mails the sign-in links and codes of the portals. A failure is not reported to the anonymous requester, who must not
/// learn whether the address is known.
/// </summary>
/// <param name="transport">The mail server.</param>
/// <param name="texts">The texts.</param>
public sealed class SmtpPortalMailer(IMailTransport transport, MailTexts texts) : IPortalMailer
{
    private const int MinutesPerDay = 1440;

    /// <inheritdoc/>
    public Task SendMagicLinkAsync(PortalMagicLinkMail mail, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(mail);
        return SendAsync(
            "portal_link",
            "Your sign-in link for :company",
            "Hello :name,\n\nopen this link to sign in:\n:link\n\n:validity",
            (mail.RecipientEmail, mail.RecipientName),
            mail.ExpiresInMinutes,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["name"] = mail.RecipientName, ["company"] = mail.CompanyName, ["link"] = mail.VerifyUrl },
            cancellationToken);
    }

    /// <inheritdoc/>
    public Task SendOtpAsync(PortalOtpMail mail, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(mail);
        return SendAsync(
            "portal_code",
            "Your sign-in code for :company",
            "Hello :name,\n\nyour code is :code.\n\n:validity",
            (mail.RecipientEmail, mail.RecipientName),
            mail.ExpiresInMinutes,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["name"] = mail.RecipientName, ["company"] = mail.CompanyName, ["code"] = mail.Code },
            cancellationToken);
    }

    private async Task SendAsync(
        string key,
        string subjectFallback,
        string bodyFallback,
        (string Address, string Name) recipient,
        int minutes,
        Dictionary<string, object?> values,
        CancellationToken cancellationToken)
    {
        var inDays = minutes >= MinutesPerDay;
        values["validity"] = await texts.GetAsync(
            inDays ? "valid_days" : "valid_minutes",
            inDays ? "Valid for :count days." : "Valid for :count minutes.",
            locale: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["count"] = inDays ? minutes / MinutesPerDay : minutes },
            cancellationToken).ConfigureAwait(false);
        var subject = await texts.GetAsync(key + "_subject", subjectFallback, locale: null, values, cancellationToken).ConfigureAwait(false);
        var body = await texts.GetAsync(key + "_body", bodyFallback, locale: null, values, cancellationToken).ConfigureAwait(false);
        _ = await transport.TrySendAsync(new OutgoingMail(recipient.Address, subject, body) { ToName = recipient.Name }, cancellationToken).ConfigureAwait(false);
    }
}
