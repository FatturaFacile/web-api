// <copyright file="SmtpOrderProposalNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SupplierPortals;
using FatturaFacile.Infrastructure.Mail;

namespace FatturaFacile.Infrastructure.SupplierPortals;

/// <summary>Sends the notices about change proposals by mail.</summary>
/// <param name="transport">The mail transport.</param>
/// <param name="texts">The translated texts.</param>
public sealed class SmtpOrderProposalNotifier(IMailTransport transport, MailTexts texts) : IOrderProposalNotifier
{
    /// <inheritdoc/>
    public Task NotifyAsync(OrderProposalNotice notice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notice);
        return NotifyCoreAsync(notice, cancellationToken);
    }

    private async Task NotifyCoreAsync(OrderProposalNotice notice, CancellationToken cancellationToken)
    {
        var (key, subjectText, bodyText, path) = notice.Status switch
        {
            OrderCollaborationRules.Approved => ("order_proposal_approved", "Your changes to order :order were accepted", "Hello :name,\n\nyour changes to order :order were accepted.\n:link", "/supplier-area/orders"),
            OrderCollaborationRules.Rejected => ("order_proposal_rejected", "Your changes to order :order were not accepted", "Hello :name,\n\nyour changes to order :order were not accepted: :reason\n:link", "/supplier-area/orders"),
            _ => ("order_proposal_submitted", "Order :order: changes proposed by :supplier", "Hello :name,\n\n:supplier proposes changes to order :order.\n:link", "/supplier-portal/change-proposals/" + notice.ProposalId.ToString("D")),
        };
        var values = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["name"] = notice.Name,
            ["supplier"] = notice.SupplierName,
            ["order"] = notice.OrderNumber,
            ["reason"] = notice.Reason ?? "-",
            ["link"] = texts.Link(path),
        };
        var subject = await texts.GetAsync(key + "_subject", subjectText, notice.Locale, values, cancellationToken).ConfigureAwait(false);
        var body = await texts.GetAsync(key + "_body", bodyText, notice.Locale, values, cancellationToken).ConfigureAwait(false);
        _ = await transport.TrySendAsync(new OutgoingMail(notice.Email, subject, body) { ToName = notice.Name }, cancellationToken).ConfigureAwait(false);
    }
}
