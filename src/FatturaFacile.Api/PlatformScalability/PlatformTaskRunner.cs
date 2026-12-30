// <copyright file="PlatformTaskRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.PlatformScalability;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Api.PlatformScalability;

/// <summary>Maintains and executes the background tasks of every tenant, each step in its own scope.</summary>
/// <param name="scopes">The scope factory.</param>
/// <param name="logger">The logger.</param>
public sealed partial class PlatformTaskRunner(IServiceScopeFactory scopes, ILogger<PlatformTaskRunner> logger)
{
    /// <summary>Processes every tenant.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>How many tasks ran.</returns>
    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        var ran = 0;
        foreach (var tenantId in await TenantsAsync(cancellationToken).ConfigureAwait(false))
        {
            var (pending, _) = await InTenantAsync(tenantId, sender => sender.Send(new MaintainBackgroundTasksCommand(), cancellationToken)).ConfigureAwait(false);
            foreach (var id in pending ?? [])
            {
                var (claimed, _) = await InTenantAsync(tenantId, sender => sender.Send(new ClaimBackgroundTaskCommand(id), cancellationToken)).ConfigureAwait(false);
                if (!claimed)
                {
                    continue;
                }

                var (_, error) = await InTenantAsync(tenantId, sender => sender.Send(new RunBackgroundTaskCommand(id), cancellationToken)).ConfigureAwait(false);
                if (error is not null)
                {
                    var (code, message) = error is DomainException domain ? (domain.Code, domain.Message) : ("task_failed", "The task failed.");
                    _ = await InTenantAsync(tenantId, sender => sender.Send(new FailBackgroundTaskCommand(id, code, message), cancellationToken)).ConfigureAwait(false);
                }

                ran++;
            }
        }

        return ran;
    }

    [LoggerMessage(EventId = 6340, Level = LogLevel.Error, Message = "Background tasks of tenant {TenantId} failed")]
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

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "One task must not stop the others; the failure is logged.")]
    private async Task<(T? Value, Exception? Error)> InTenantAsync<T>(Guid tenantId, Func<ISender, Task<T>> send)
    {
        try
        {
            var scope = scopes.CreateAsyncScope();
            await using (scope.ConfigureAwait(false))
            {
                scope.ServiceProvider.GetRequiredService<ITenantProvider>().SetTenant(tenantId);
                return (await send(scope.ServiceProvider.GetRequiredService<ISender>()).ConfigureAwait(false), null);
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            LogFailed(logger, exception, tenantId);
            return (default, exception);
        }
    }
}
