// <copyright file="SmtpStatementMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Crm.Insights;
using FatturaFacile.Infrastructure.Mail;

namespace FatturaFacile.Infrastructure.Crm;

/// <summary>Mails the account statement of a contact as text; a failure is reported to the sender.</summary>
/// <param name="transport">The mail server.</param>
/// <param name="texts">The texts.</param>
public sealed class SmtpStatementMailer(IMailTransport transport, MailTexts texts) : IStatementMailer
{
    /// <inheritdoc/>
    public Task SendAsync(ContactStatementDto statement, string recipient, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(statement);
        return SendCoreAsync(statement, recipient, cancellationToken);
    }

    private static string Money(decimal amount) => amount.ToString("0.00", CultureInfo.InvariantCulture);

    private async Task SendCoreAsync(ContactStatementDto statement, string recipient, CancellationToken cancellationToken)
    {
        var values = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["name"] = statement.Contact.DisplayName,
            ["date"] = statement.AsOf.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
            ["total"] = Money(statement.TotalDue),
        };
        var subject = await texts.GetAsync("statement_subject", "Account statement as of :date", locale: null, values, cancellationToken).ConfigureAwait(false);
        var intro = await texts.GetAsync("statement_intro", "Hello :name,\n\nthis is your account statement as of :date.", locale: null, values, cancellationToken).ConfigureAwait(false);
        var header = await texts.GetAsync("statement_columns", "Date | Document | Reference | Debit | Credit | Balance", locale: null, values: null, cancellationToken).ConfigureAwait(false);
        var total = await texts.GetAsync("statement_total", "Total due: :total", locale: null, values, cancellationToken).ConfigureAwait(false);
        var lines = statement.Lines.Select(l => string.Join(
            " | ",
            l.Date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
            l.DocumentType,
            l.Reference,
            Money(l.Debit),
            Money(l.Credit),
            Money(l.Balance)));
        var body = intro + "\n\n" + string.Join('\n', lines.Prepend(header)) + "\n\n" + total;
        await transport.SendAsync(new OutgoingMail(recipient, subject, body), cancellationToken).ConfigureAwait(false);
    }
}
