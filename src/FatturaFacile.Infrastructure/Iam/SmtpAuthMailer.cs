// <copyright file="SmtpAuthMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Infrastructure.Mail;

namespace FatturaFacile.Infrastructure.Iam;

/// <summary>
/// Mails the messages of the authentication flows. A failed delivery does not fail a request that would otherwise reveal
/// whether an account exists, or undo what was already saved; a one-time code or the support credentials do fail.
/// </summary>
/// <param name="transport">The mail server.</param>
/// <param name="texts">The texts.</param>
public sealed class SmtpAuthMailer(IMailTransport transport, MailTexts texts) : IAuthMailer
{
    /// <inheritdoc/>
    public Task SendAsync(AuthMail mail, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(mail);
        return SendCoreAsync(mail, cancellationToken);
    }

    private static (string Key, string Subject, string Body) Text(AuthMailKind kind) => kind switch
    {
        AuthMailKind.PasswordReset => ("password_reset", "Reset your password", "Hello :name,\n\nopen this link to choose a new password:\n:link\n\nIt expires on :expires (UTC). If you did not ask for it, ignore this message."),
        AuthMailKind.EmailVerification => ("email_verification", "Confirm your email address", "Hello :name,\n\nopen this link to confirm your email address:\n:link\n\nIt expires on :expires (UTC)."),
        AuthMailKind.TwoFactorCode => ("two_factor", "Your verification code", "Hello :name,\n\nyour verification code is :code. It expires on :expires (UTC)."),
        AuthMailKind.AccessApproved => ("access_approved", "Your access request was approved", "Hello :name,\n\nyour access request was approved. Sign in at :link"),
        AuthMailKind.AccessRejected => ("access_rejected", "Your access request was not approved", "Hello :name,\n\nyour access request was not approved. Contact your administrator for details."),
        AuthMailKind.SupportBootstrapped => ("support_bootstrapped", "Support account created", "The support account was created. Initial password: :code\nSign in at :link and change it."),
        AuthMailKind.Invitation => ("invitation", "You are invited to Fattura Facile", "Hello,\n\nyou were invited to join a company on Fattura Facile. Open this link to accept:\n:link\n\nIt expires on :expires (UTC)."),
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown authentication message."),
    };

    private async Task SendCoreAsync(AuthMail mail, CancellationToken cancellationToken)
    {
        var (key, subjectFallback, bodyFallback) = Text(mail.Kind);
        var link = mail.Kind switch
        {
            AuthMailKind.PasswordReset => texts.Link("/reset-password?token=" + Uri.EscapeDataString(mail.Token)),
            AuthMailKind.EmailVerification => texts.Link("/verify-email?token=" + Uri.EscapeDataString(mail.Token)),
            AuthMailKind.Invitation => texts.Link("/accept-invitation?token=" + Uri.EscapeDataString(mail.Token)),
            AuthMailKind.TwoFactorCode or AuthMailKind.AccessApproved or AuthMailKind.AccessRejected or AuthMailKind.SupportBootstrapped => texts.Link("/login"),
            _ => throw new ArgumentOutOfRangeException(nameof(mail), mail.Kind, "Unknown authentication message."),
        };
        var values = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["name"] = mail.ToName,
            ["link"] = link,
            ["code"] = mail.Token,
            ["expires"] = mail.ExpiresAt.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture),
        };
        var subject = await texts.GetAsync(key + "_subject", subjectFallback, mail.Locale, values, cancellationToken).ConfigureAwait(false);
        var body = await texts.GetAsync(key + "_body", bodyFallback, mail.Locale, values, cancellationToken).ConfigureAwait(false);
        var message = new OutgoingMail(mail.ToEmail, subject, body) { ToName = mail.ToName };
        if (mail.Kind is AuthMailKind.TwoFactorCode or AuthMailKind.SupportBootstrapped)
        {
            await transport.SendAsync(message, cancellationToken).ConfigureAwait(false);
            return;
        }

        _ = await transport.TrySendAsync(message, cancellationToken).ConfigureAwait(false);
    }
}
