// <copyright file="OaiTransmissionRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.OpenApiInvoice;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Api.OpenApiInvoice;

/// <summary>
/// Transmits the queued invoices and applies the stored callbacks of every tenant; each one has its own scope, so one failure
/// does not stop the others.
/// Only identifiers are logged.
/// </summary>
/// <param name="scopes">The scope factory.</param>
/// <param name="logger">The logger.</param>
public sealed partial class OaiTransmissionRunner(IServiceScopeFactory scopes, ILogger<OaiTransmissionRunner> logger)
{
    /// <summary>Processes every tenant.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>How many invoices were sent to the service.</returns>
    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        var sent = 0;
        foreach (var tenantId in await TenantsAsync(cancellationToken).ConfigureAwait(false))
        {
            var due = await InTenantAsync(tenantId, sender => sender.Send(new ListDueOaiTransmissionsQuery(), cancellationToken)).ConfigureAwait(false);
            foreach (var id in due ?? [])
            {
                if (await InTenantAsync(tenantId, sender => sender.Send(new TransmitOaiInvoiceCommand(id), cancellationToken)).ConfigureAwait(false))
                {
                    sent++;
                }
            }
        }

        return sent;
    }

    /// <summary>Applies the stored callbacks of every tenant.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>How many callbacks were applied.</returns>
    public async Task<int> ApplyCallbacksAsync(CancellationToken cancellationToken)
    {
        var applied = 0;
        foreach (var tenantId in await TenantsAsync(cancellationToken).ConfigureAwait(false))
        {
            var due = await InTenantAsync(tenantId, sender => sender.Send(new ListDueOaiWebhookEventsQuery(), cancellationToken)).ConfigureAwait(false);
            foreach (var id in due ?? [])
            {
                var outcome = await InTenantAsync<bool?>(tenantId, async sender => await sender.Send(new ApplyOaiWebhookEventCommand(id), cancellationToken).ConfigureAwait(false)).ConfigureAwait(false);
                if (outcome is null)
                {
                    // Recorded in a new scope, so nothing of the failed attempt is saved with it.
                    _ = await InTenantAsync(tenantId, sender => sender.Send(new FailOaiWebhookEventCommand(id), cancellationToken)).ConfigureAwait(false);
                }
                else if (outcome.Value)
                {
                    applied++;
                }
            }
        }

        return applied;
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "OpenAPI Invoice background work of tenant {TenantId} failed")]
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

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "One invoice or callback must not stop the others; the failure is logged.")]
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
