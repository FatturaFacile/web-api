// <copyright file="SmtpSignatureNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ElectronicSignature;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Infrastructure.Mail;

namespace FatturaFacile.Infrastructure.ElectronicSignature;

/// <summary>Mails the messages of the signature workflow, to the signers or to the sender of the envelope.</summary>
/// <param name="transport">The mail server.</param>
/// <param name="texts">The texts.</param>
/// <param name="users">The accounts, for the sender of the envelope.</param>
public sealed class SmtpSignatureNotifier(IMailTransport transport, MailTexts texts, IUserDirectory users) : ISignatureNotifier
{
    /// <inheritdoc/>
    public Task SendAsync(SignatureMail mail, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(mail);
        return SendCoreAsync(mail, cancellationToken);
    }

    private static (string Subject, string Body) Fallback(string kind) => kind switch
    {
        "request" => ("Signature requested: :title", "Hello :name,\n\nplease sign \":title\":\n:link"),
        "reminder" => ("Reminder, signature requested: :title", "Hello :name,\n\n\":title\" still waits for your signature:\n:link"),
        "completed" => ("Signed: :title", "Hello :name,\n\n\":title\" has been signed by everyone. Verification code: :code\n:link"),
        "declined" => ("Declined: :title", ":name declined to sign \":title\". :reason"),
        "expired" => ("Expired: :title", "The signature request \":title\" expired."),
        _ => (":title", ":title"),
    };

    private async Task SendCoreAsync(SignatureMail mail, CancellationToken cancellationToken)
    {
        var to = mail.ToEmail;
        var locale = mail.Locale;
        if (to is null && mail.OwnerUserId is { } owner)
        {
            var user = await users.FindAsync(owner, cancellationToken).ConfigureAwait(false);
            to = user?.Email;
            locale = user?.Locale ?? locale;
        }

        if (string.IsNullOrWhiteSpace(to))
        {
            return;
        }

        var link = mail.Token is { } token
            ? texts.Link("/sign/" + Uri.EscapeDataString(token))
            : texts.Link("/verify-signature?code=" + Uri.EscapeDataString(mail.VerificationCode));
        var values = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["name"] = mail.ToName,
            ["title"] = mail.Title,
            ["link"] = link,
            ["code"] = mail.VerificationCode,
            ["reason"] = mail.Reason ?? string.Empty,
        };
        var (subjectFallback, bodyFallback) = Fallback(mail.Kind);
        var subject = await texts.GetAsync("signature_" + mail.Kind + "_subject", subjectFallback, locale, values, cancellationToken).ConfigureAwait(false);
        var body = await texts.GetAsync("signature_" + mail.Kind + "_body", bodyFallback, locale, values, cancellationToken).ConfigureAwait(false);
        var isSigner = mail.Token is not null;
        if (isSigner && !string.IsNullOrWhiteSpace(mail.Subject))
        {
            subject = mail.Subject;
        }

        if (isSigner && !string.IsNullOrWhiteSpace(mail.Message))
        {
            body = mail.Message + "\n\n" + body;
        }

        await transport.SendAsync(new OutgoingMail(to, subject, body), cancellationToken).ConfigureAwait(false);
    }
}
