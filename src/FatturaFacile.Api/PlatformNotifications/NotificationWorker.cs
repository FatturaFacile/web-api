// <copyright file="NotificationWorker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Platform.Notifications;

namespace FatturaFacile.Api.PlatformNotifications;

/// <summary>Runs the background work of the notification centre, one company at a time.</summary>
/// <param name="scopes">The scope factory.</param>
/// <param name="logger">The log.</param>
public sealed partial class NotificationWorker(IServiceScopeFactory scopes, ILogger<NotificationWorker> logger)
{
    /// <summary>Sends the held messages that are due.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task FlushAsync(CancellationToken cancellationToken) => RunAsync(
        (finder, token) => finder.WithDueDeliveriesAsync(token),
        (services, token) => services.GetRequiredService<NotificationDeliveryFlusher>().FlushAsync(token),
        cancellationToken);

    /// <summary>Evaluates the alert rules.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task EvaluateAlertsAsync(CancellationToken cancellationToken) => RunAsync(
        (finder, token) => finder.WithActiveRulesAsync(token),
        (services, token) => services.GetRequiredService<NotificationThresholdEvaluator>().EvaluateAsync(token),
        cancellationToken);

    [LoggerMessage(EventId = 2600, Level = LogLevel.Error, Message = "The notification work of company {TenantId} failed")]
    private static partial void Failed(ILogger logger, Exception exception, Guid tenantId);

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "One company must not stop the others; the failure is logged.")]
    private async Task RunAsync(
        Func<NotificationWorkFinder, CancellationToken, Task<IReadOnlyList<Guid>>> find,
        Func<IServiceProvider, CancellationToken, Task<int>> work,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<Guid> tenants;
        var listing = scopes.CreateAsyncScope();
        await using (listing.ConfigureAwait(false))
        {
            tenants = await find(listing.ServiceProvider.GetRequiredService<NotificationWorkFinder>(), cancellationToken).ConfigureAwait(false);
        }

        foreach (var tenantId in tenants)
        {
            try
            {
                var scope = scopes.CreateAsyncScope();
                await using (scope.ConfigureAwait(false))
                {
                    scope.ServiceProvider.GetRequiredService<ITenantProvider>().SetTenant(tenantId);
                    _ = await work(scope.ServiceProvider, cancellationToken).ConfigureAwait(false);
                }
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                Failed(logger, exception, tenantId);
            }
        }
    }
}
