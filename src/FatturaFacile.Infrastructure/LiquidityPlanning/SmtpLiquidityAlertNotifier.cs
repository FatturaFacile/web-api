// <copyright file="SmtpLiquidityAlertNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Alerts;
using FatturaFacile.Application.Settings.TenantUsers;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Infrastructure.Mail;

namespace FatturaFacile.Infrastructure.LiquidityPlanning;

/// <summary>
/// Mails a liquidity alert when its mail is enabled, to the listed addresses or else to the owners and administrators of
/// the company. A failed delivery never fails the evaluation of the alerts.
/// </summary>
/// <param name="transport">The mail server.</param>
/// <param name="texts">The texts.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="directory">The member accounts.</param>
public sealed class SmtpLiquidityAlertNotifier(
    IMailTransport transport,
    MailTexts texts,
    IRepository<TenantMembership> memberships,
    IMemberDirectory directory) : ILiquidityAlertNotifier
{
    /// <inheritdoc/>
    public Task NotifyAsync(LiquidityAlertNotice notice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notice);
        return notice.EmailEnabled ? NotifyCoreAsync(notice, cancellationToken) : Task.CompletedTask;
    }

    private async Task<IReadOnlyList<string>> RecipientsAsync(LiquidityAlertNotice notice, CancellationToken cancellationToken)
    {
        if (notice.Recipients.Count > 0 || notice.TenantId is not { } tenantId)
        {
            return notice.Recipients;
        }

        var members = await memberships
            .ListAsync(m => m.TenantId == tenantId && m.SuspendedAt == null && (m.Role == TenantRoles.Owner || m.Role == TenantRoles.Admin), cancellationToken)
            .ConfigureAwait(false);
        var accounts = await directory.ListAsync([.. members.Select(m => m.UserId)], cancellationToken).ConfigureAwait(false);
        return [.. accounts.Where(a => a.IsActive).Select(a => a.Email)];
    }

    private async Task NotifyCoreAsync(LiquidityAlertNotice notice, CancellationToken cancellationToken)
    {
        var link = await texts.GetAsync(
            "open_link",
            "Open: :link",
            notice.Locale,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["link"] = texts.Link(notice.Link) },
            cancellationToken).ConfigureAwait(false);
        var recipients = await RecipientsAsync(notice, cancellationToken).ConfigureAwait(false);
        foreach (var recipient in recipients.Where(r => !string.IsNullOrWhiteSpace(r)).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            _ = await transport.TrySendAsync(new OutgoingMail(recipient, notice.Subject, notice.Body + "\n\n" + link), cancellationToken).ConfigureAwait(false);
        }
    }
}
