// <copyright file="AlertNotifications.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Domain.LiquidityPlanning;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.LiquidityPlanning.Alerts;

/// <summary>
/// Sends the notifications of the alerts (Laravel "AlertService::notify"): the dashboard notice and, when enabled, the mail, in the
/// language of the company (German for a Swiss company, Italian otherwise). An acknowledged alert is not notified again, and a
/// notified alert waits for the cooldown of the settings.
/// </summary>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="notifier">The notifier.</param>
/// <param name="textsLoader">The texts of the notifications.</param>
public sealed class AlertNotifications(IRepository<Tenant> tenants, ITenantProvider tenantProvider, ILiquidityAlertNotifier notifier, LiquidityTextsLoader textsLoader)
{
    private const string DashboardLink = "/liquidity-planning";

    /// <summary>Tells whether the alert is due for a notification now.</summary>
    /// <param name="alert">The alert.</param>
    /// <param name="settings">The settings.</param>
    /// <param name="now">The current instant.</param>
    /// <returns><see langword="true"/> when the alert is open and was not notified within the cooldown.</returns>
    public static bool IsDue(LiquidityAlert alert, LiquiditySettings settings, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(alert);
        ArgumentNullException.ThrowIfNull(settings);
        return !string.Equals(alert.Status, LiquidityAlertStatuses.Acknowledged, StringComparison.Ordinal)
            && (alert.LastNotifiedAt is not { } last || last.AddHours(settings.AlertCooldownHours) <= now);
    }

    /// <summary>Sends the notification of an alert.</summary>
    /// <param name="alert">The alert.</param>
    /// <param name="condition">The condition it was raised for.</param>
    /// <param name="settings">The settings.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the notification is handed to the transport.</returns>
    public Task NotifyAsync(LiquidityAlert alert, AlertCondition condition, LiquiditySettings settings, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(alert);
        ArgumentNullException.ThrowIfNull(condition);
        ArgumentNullException.ThrowIfNull(settings);
        return NotifyCoreAsync(alert, condition, settings, cancellationToken);
    }

    private async Task NotifyCoreAsync(LiquidityAlert alert, AlertCondition condition, LiquiditySettings settings, CancellationToken cancellationToken)
    {
        var tenant = tenantProvider.TenantId is { } tenantId ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        var locale = string.Equals(tenant?.Country, "CH", StringComparison.OrdinalIgnoreCase) ? LocaleCode.GermanSwitzerland : LocaleCode.ItalianItaly;
        var texts = await textsLoader.LoadAsync(locale, cancellationToken).ConfigureAwait(false);
        var title = texts.Get(condition.TitleKey);
        var body = texts.Get(condition.MessageKey, condition.Params);
        IReadOnlyList<string> recipients = [.. LiquidityFormat.Emails(settings.NotifyEmailsJson).Where(email => email.Length > 0).Distinct(StringComparer.Ordinal)];
        var subject = "[" + texts.Get("lpApi.severity." + condition.Severity) + "] " + title;
        var notice = new LiquidityAlertNotice(tenantProvider.TenantId, alert.Id, condition.Severity, locale.Value, title, body, subject, DashboardLink, settings.EmailAlertsEnabled, recipients);
        await notifier.NotifyAsync(notice, cancellationToken).ConfigureAwait(false);
    }
}
