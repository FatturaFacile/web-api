// <copyright file="CommunicationSiemAlertNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Communication;
using FatturaFacile.Application.Settings.TenantUsers;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.Siem;

/// <summary>E-mails security alerts to the owners and administrators through the communication module.</summary>
/// <param name="scopes">The scope factory; alerts are raised before a tenant is active.</param>
/// <param name="logger">The logger.</param>
public sealed partial class CommunicationSiemAlertNotifier(IServiceScopeFactory scopes, ILogger<CommunicationSiemAlertNotifier> logger) : ISiemAlertNotifier
{
    /// <inheritdoc/>
    public Task NotifyAsync(SiemAlert alert, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(alert);
        return NotifyCoreAsync(alert, cancellationToken);
    }

    [LoggerMessage(EventId = 3100, Level = LogLevel.Warning, Message = "The security alert {Kind} of tenant {TenantId} could not be sent")]
    private static partial void NotSent(ILogger logger, Exception exception, string kind, Guid tenantId);

    private static string Fill(string text, IReadOnlyDictionary<string, object?> values) => values.Aggregate(
        text,
        (current, pair) => current.Replace("{" + pair.Key + "}", Convert.ToString(pair.Value, CultureInfo.InvariantCulture), StringComparison.Ordinal));

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A failed alert must never block a sign-in.")]
    private async Task NotifyCoreAsync(SiemAlert alert, CancellationToken cancellationToken)
    {
        try
        {
            var scope = scopes.CreateAsyncScope();
            await using (scope.ConfigureAwait(false))
            {
                var services = scope.ServiceProvider;
                services.GetRequiredService<ITenantProvider>().SetTenant(alert.TenantId);
                var members = await services.GetRequiredService<IRepository<TenantMembership>>()
                    .ListAsync(m => m.TenantId == alert.TenantId && m.SuspendedAt == null && (m.Role == TenantRoles.Owner || m.Role == TenantRoles.Admin), cancellationToken)
                    .ConfigureAwait(false);
                var accounts = await services.GetRequiredService<IMemberDirectory>().ListAsync([.. members.Select(m => m.UserId)], cancellationToken).ConfigureAwait(false);
                var translator = services.GetRequiredService<ITranslator>();
                var key = "siem_access_logs.alerts." + alert.Kind;
                var subject = await translator.TranslateAsync(key + ".title", locale: null, parameters: null, cancellationToken).ConfigureAwait(false) ?? "Security alert";
                var body = await translator.TranslateAsync(key + ".body", locale: null, parameters: null, cancellationToken).ConfigureAwait(false) ?? alert.Kind;
                var dispatcher = services.GetRequiredService<CommunicationDispatcher>();
                var setting = await dispatcher.SettingAsync(CommunicationChannelCodes.Email, cancellationToken).ConfigureAwait(false);
                foreach (var account in accounts.Where(a => !string.IsNullOrWhiteSpace(a.Email)))
                {
                    var message = new OutboundMessage(CommunicationChannelCodes.Email, account.Email, subject, Fill(body, alert.Values), "siem_security_alert");
                    _ = await dispatcher.DispatchAsync(message, setting, cancellationToken).ConfigureAwait(false);
                }
            }
        }
        catch (Exception exception)
        {
            NotSent(logger, exception, alert.Kind, alert.TenantId);
        }
    }
}
