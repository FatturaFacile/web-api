// <copyright file="SmtpSafetySheetMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.SafetySheets;
using FatturaFacile.Infrastructure.Mail;

namespace FatturaFacile.Infrastructure.Inventory;

/// <summary>Mails the safety data sheets of a delivery; a failure is reported so the delivery is recorded as failed.</summary>
/// <param name="transport">The mail server.</param>
/// <param name="texts">The texts.</param>
public sealed class SmtpSafetySheetMailer(IMailTransport transport, MailTexts texts) : ISafetySheetMailer
{
    /// <inheritdoc/>
    public Task SendAsync(string deliveryNoteNumber, string recipient, IReadOnlyList<SafetySheetFile> sheets, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sheets);
        return SendCoreAsync(deliveryNoteNumber, recipient, sheets, cancellationToken);
    }

    private async Task SendCoreAsync(string deliveryNoteNumber, string recipient, IReadOnlyList<SafetySheetFile> sheets, CancellationToken cancellationToken)
    {
        var values = new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = deliveryNoteNumber };
        var subject = await texts.GetAsync("safety_sheets_subject", "Safety data sheets of delivery note :number", locale: null, values, cancellationToken).ConfigureAwait(false);
        var body = await texts.GetAsync("safety_sheets_body", "Attached are the safety data sheets of the goods of delivery note :number.", locale: null, values, cancellationToken).ConfigureAwait(false);
        var mail = new OutgoingMail(recipient, subject, body)
        {
            Attachments = [.. sheets.Select(s => new MailAttachment(s.FileName, s.ContentType, s.Content))],
        };
        await transport.SendAsync(mail, cancellationToken).ConfigureAwait(false);
    }
}
