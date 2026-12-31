// <copyright file="SdsDispatchRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DangerousGoods;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Api.DangerousGoods;

/// <summary>Sends the queued safety data sheets of every company.</summary>
/// <param name="scopes">The scope factory.</param>
/// <param name="logger">The logger.</param>
public sealed partial class SdsDispatchRunner(IServiceScopeFactory scopes, ILogger<SdsDispatchRunner> logger)
{
    /// <summary>Runs one pass.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of sheets sent.</returns>
    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        var sent = 0;
        foreach (var tenantId in await TenantsAsync(cancellationToken).ConfigureAwait(false))
        {
            var queued = await InTenantAsync(tenantId, sender => sender.Send(new ListQueuedSdsDeliveriesQuery(), cancellationToken)).ConfigureAwait(false);
            foreach (var id in queued ?? [])
            {
                if (await InTenantAsync(tenantId, sender => sender.Send(new ProcessSdsDeliveryCommand(id), cancellationToken)).ConfigureAwait(false))
                {
                    sent++;
                }
            }
        }

        return sent;
    }

    [LoggerMessage(EventId = 6003, Level = LogLevel.Error, Message = "Safety data sheet dispatch of tenant {TenantId} failed")]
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
