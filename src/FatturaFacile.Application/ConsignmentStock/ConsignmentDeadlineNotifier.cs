// <copyright file="ConsignmentDeadlineNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Puts the statutory deadline alerts in the notification centre of the finance, operations and sales roles.
/// </summary>
/// <param name="memberships">The memberships.</param>
/// <param name="notifications">The notifications.</param>
/// <param name="views">The names.</param>
/// <param name="texts">The texts.</param>
/// <param name="tenantProvider">The active company.</param>
public sealed class ConsignmentDeadlineNotifier(
    IRepository<TenantMembership> memberships,
    IRepository<UserNotification> notifications,
    ConsignmentViews views,
    ConsignmentTexts texts,
    ITenantProvider tenantProvider)
{
    private static readonly string[] Roles = ["owner", "admin", "accountant", "operations_manager", "cfo", "sales"];

    /// <summary>Notifies.</summary>
    /// <param name="stage">"DAYS_30", "DAYS_7" or "EXPIRED".</param>
    /// <param name="agreement">The agreement.</param>
    /// <param name="lot">The lot.</param>
    /// <param name="daysRemaining">The days left.</param>
    /// <param name="autoInvoiced">Whether the lot was invoiced.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task NotifyAsync(
        string stage,
        ConsignmentAgreement agreement,
        ConsignmentLotPosition lot,
        int daysRemaining,
        bool autoInvoiced,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(stage);
        ArgumentNullException.ThrowIfNull(agreement);
        ArgumentNullException.ThrowIfNull(lot);
        return NotifyCoreAsync(stage, agreement, lot, daysRemaining, autoInvoiced, cancellationToken);
    }

    private async Task NotifyCoreAsync(
        string stage,
        ConsignmentAgreement agreement,
        ConsignmentLotPosition lot,
        int daysRemaining,
        bool autoInvoiced,
        CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId.GetValueOrDefault();
        var recipients = await memberships.ListAsync(
            m => m.TenantId == tenantId && m.SuspendedAt == null && Roles.Contains(m.Role),
            cancellationToken).ConfigureAwait(false);
        if (recipients.Count == 0)
        {
            return;
        }

        var partners = await views.PartnersAsync([agreement.PartnerId], cancellationToken).ConfigureAwait(false);
        var items = await views.ProductsAsync([lot.ProductId], cancellationToken).ConfigureAwait(false);
        (string Name, object? Value)[] values =
        [
            ("agreement_number", agreement.AgreementNumber),
            ("partner_name", ConsignmentViews.NameOf(partners.GetValueOrDefault(agreement.PartnerId))),
            ("product_name", items.GetValueOrDefault(lot.ProductId)?.Name),
            ("ddt_number", lot.SourceDdtNumber),
            ("deadline_date", lot.DeadlineDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)),
            ("days_remaining", daysRemaining),
            ("open_qty", lot.RemainingQuantity),
            ("auto_invoiced", autoInvoiced),
        ];
        var title = await texts.TextAsync("NOTIFY.TITLE_" + stage, cancellationToken, values).ConfigureAwait(false);
        var body = await texts.TextAsync("NOTIFY.BODY_" + stage, cancellationToken, values).ConfigureAwait(false);
        foreach (var userId in recipients.Select(m => m.UserId).Distinct())
        {
            var notification = new UserNotification
            {
                UserId = userId,
                Type = "consignment_deadline",
                Category = "consignment_stock",
                Title = title,
                Body = body,
                Url = "/consignment-stock/lots",
            };
            notification.AssignTenant(tenantId);
            await notifications.AddAsync(notification, cancellationToken).ConfigureAwait(false);
        }
    }
}
