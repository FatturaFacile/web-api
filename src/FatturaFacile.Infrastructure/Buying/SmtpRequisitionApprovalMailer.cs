// <copyright file="SmtpRequisitionApprovalMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Infrastructure.Mail;

namespace FatturaFacile.Infrastructure.Buying;

/// <summary>
/// Mails an approver the one-click links. A failed delivery never fails the requisition: the approval stays available in
/// the application and by push notification.
/// </summary>
/// <param name="transport">The mail server.</param>
/// <param name="texts">The texts.</param>
public sealed class SmtpRequisitionApprovalMailer(IMailTransport transport, MailTexts texts) : IRequisitionApprovalMailer
{
    /// <inheritdoc/>
    public Task SendAsync(RequisitionApprovalMail mail, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(mail);
        return SendCoreAsync(mail, cancellationToken);
    }

    private async Task SendCoreAsync(RequisitionApprovalMail mail, CancellationToken cancellationToken)
    {
        var values = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["approve"] = mail.ApproveUrl,
            ["reject"] = mail.RejectUrl,
            ["expires"] = mail.ExpiresAt.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture),
        };
        var links = await texts.GetAsync("approval_links", "Approve: :approve\nReject: :reject\n\nThe links expire on :expires (UTC).", locale: null, values, cancellationToken).ConfigureAwait(false);
        _ = await transport.TrySendAsync(new OutgoingMail(mail.Recipient, mail.Subject, mail.Body + "\n\n" + links), cancellationToken).ConfigureAwait(false);
    }
}
