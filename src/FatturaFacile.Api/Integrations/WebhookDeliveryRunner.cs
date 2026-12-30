// <copyright file="WebhookDeliveryRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Integrations.Webhooks;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Api.Integrations;

/// <summary>
/// Sends the due deliveries and applies the retention for every tenant; each step has its own scope, so one failure does
/// not stop the others. Only identifiers are logged.
/// </summary>
/// <param name="scopes">The scope factory.</param>
/// <param name="logger">The logger.</param>
public sealed partial class WebhookDeliveryRunner(IServiceScopeFactory scopes, ILogger<WebhookDeliveryRunner> logger)
{
    /// <summary>Processes every tenant.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>How many attempts were made.</returns>
    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        var sent = 0;
        foreach (var tenantId in await TenantsAsync(cancellationToken).ConfigureAwait(false))
        {
            var due = await InTenantAsync(tenantId, sender => sender.Send(new ListDueWebhookDeliveriesQuery(), cancellationToken)).ConfigureAwait(false);
            foreach (var id in due ?? [])
            {
                if (await InTenantAsync(tenantId, sender => sender.Send(new ProcessWebhookDeliveryCommand(id), cancellationToken)).ConfigureAwait(false))
                {
                    sent++;
                }
            }

            _ = await InTenantAsync(tenantId, sender => sender.Send(new PurgeWebhookDeliveriesCommand(), cancellationToken)).ConfigureAwait(false);
        }

        return sent;
    }

    [LoggerMessage(EventId = 2902, Level = LogLevel.Error, Message = "Webhook deliveries of tenant {TenantId} failed")]
    private static partial void LogFailed(ILogger logger, Exception exception, Guid tenantId);

    private async Task<List<Guid>> TenantsAsync(CancellationToken cancellationToken)
    {
        var scope = scopes.CreateAsyncScope();
        await using (scope.ConfigureAwait(false))
        {
            var provider = scope.ServiceProvider.GetRequiredService<ITenantProvider>();
            using var global = provider.BeginGlobalScope();
            var tenants = await scope.ServiceProvider.GetRequiredService<IRepository<Tenant>>().ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
            return [.. tenants.Select(x => x.Id)];
        }
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "One delivery must not stop the others; the failure is logged.")]
    private async Task<T?> InTenantAsync<T>(Guid tenantId, Func<ISender, Task<T>> send)
    {
        try
        {
            var scope = scopes.CreateAsyncScope();
            await using (scope.ConfigureAwait(false))
            {
                scope.ServiceProvider.GetRequiredService<ITenantProvider>().SetTenant(tenantId);
                return await send(scope.ServiceProvider.GetRequiredService<ISender>()).ConfigureAwait(false);
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            LogFailed(logger, exception, tenantId);
            return default;
        }
    }
}
