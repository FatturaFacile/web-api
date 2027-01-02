// <copyright file="SurveyWorkerRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.CustomerSatisfaction;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Api.CustomerSatisfaction;

/// <summary>
/// Runs the survey jobs company by company (Laravel "surveys:process-dispatches" and "surveys:enqueue-semi-annual").
/// </summary>
/// <param name="scopes">The service scopes.</param>
/// <param name="logger">The logger.</param>
public sealed partial class SurveyWorkerRunner(IServiceScopeFactory scopes, ILogger<SurveyWorkerRunner> logger)
{
    /// <summary>Schedules the due relationship surveys of every active company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The surveys evaluated.</returns>
    public async Task<int> EnqueueSemiAnnualAsync(CancellationToken cancellationToken)
    {
        var scheduled = 0;
        foreach (var tenantId in await TenantsAsync(cancellationToken).ConfigureAwait(false))
        {
            scheduled += await InTenantAsync(tenantId, sender => sender.Send(new EnqueueSemiAnnualSurveysCommand(), cancellationToken)).ConfigureAwait(false);
        }

        return scheduled;
    }

    /// <summary>Sends the due invitations of every active company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The messages sent.</returns>
    public async Task<int> SendDueAsync(CancellationToken cancellationToken)
    {
        var sent = 0;
        foreach (var tenantId in await TenantsAsync(cancellationToken).ConfigureAwait(false))
        {
            var result = await InTenantAsync(tenantId, sender => sender.Send(new ProcessSurveyDispatchesCommand(), cancellationToken)).ConfigureAwait(false);
            sent += result?.Sent ?? 0;
        }

        return sent;
    }

    [LoggerMessage(EventId = 6810, Level = LogLevel.Error, Message = "Customer satisfaction job of tenant {TenantId} failed")]
    private static partial void LogFailed(ILogger logger, Exception exception, Guid tenantId);

    private async Task<List<Guid>> TenantsAsync(CancellationToken cancellationToken)
    {
        var scope = scopes.CreateAsyncScope();
        await using (scope.ConfigureAwait(false))
        {
            var provider = scope.ServiceProvider.GetRequiredService<ITenantProvider>();
            using var global = provider.BeginGlobalScope();
            var tenants = await scope.ServiceProvider.GetRequiredService<IRepository<Tenant>>()
                .ListAsync(t => t.Status == TenantStatus.Active && !t.IsMaintenance, cancellationToken)
                .ConfigureAwait(false);
            return [.. tenants.Select(t => t.Id)];
        }
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "One company must not stop the others; the failure is logged.")]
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
