// <copyright file="SmtpSupplierBankChangeNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SupplierPortals;
using FatturaFacile.Infrastructure.Mail;

namespace FatturaFacile.Infrastructure.SupplierPortals;

/// <summary>Mails the notices about bank detail changes; a failed delivery never fails the stored change.</summary>
/// <param name="transport">The mail server.</param>
/// <param name="texts">The texts.</param>
public sealed class SmtpSupplierBankChangeNotifier(IMailTransport transport, MailTexts texts) : ISupplierBankChangeNotifier
{
    /// <inheritdoc/>
    public Task NotifyAsync(SupplierBankChangeNotice notice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notice);
        return NotifyCoreAsync(notice, cancellationToken);
    }

    private static (string Key, string Subject, string Body) Text(SupplierBankChangeNoticeKind kind) => kind switch
    {
        SupplierBankChangeNoticeKind.Requested => ("supplier_bank_requested", "Change of your bank details requested at :company", "Hello :name,\n\na change of the bank account :company pays you on was requested. New account: :iban\n\nIt is not applied until it has been verified and approved. If you did not ask for it, contact :company at once.\n:link"),
        SupplierBankChangeNoticeKind.Approved => ("supplier_bank_approved", "Your bank details at :company were changed", "Hello :name,\n\nthe change was approved. From now on :company pays you on: :iban\n\nIf you did not ask for it, contact :company at once.\n:link"),
        SupplierBankChangeNoticeKind.Rejected => ("supplier_bank_rejected", "Change of your bank details refused by :company", "Hello :name,\n\nthe requested change to the account :iban was refused. The account on file stays as it was.\n:link"),
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown notice."),
    };

    private async Task NotifyCoreAsync(SupplierBankChangeNotice notice, CancellationToken cancellationToken)
    {
        var values = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["name"] = notice.Name,
            ["company"] = notice.BuyerCompany,
            ["iban"] = notice.MaskedIban,
            ["link"] = texts.Link("/supplier-area/bank"),
        };
        var (key, subjectFallback, bodyFallback) = Text(notice.Kind);
        var subject = await texts.GetAsync(key + "_subject", subjectFallback, notice.Locale, values, cancellationToken).ConfigureAwait(false);
        var body = await texts.GetAsync(key + "_body", bodyFallback, notice.Locale, values, cancellationToken).ConfigureAwait(false);
        _ = await transport.TrySendAsync(new OutgoingMail(notice.Email, subject, body) { ToName = notice.Name }, cancellationToken).ConfigureAwait(false);
    }
}
