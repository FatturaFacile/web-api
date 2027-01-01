// <copyright file="ConsignmentDeadlineRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ConsignmentStock;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Api.ConsignmentStock;

/// <summary>
/// Runs the statutory deadline of the consignment stock company by company (Laravel "consignment-stock:enforce-deadlines").
/// </summary>
/// <param name="scopes">The service scopes.</param>
/// <param name="logger">The logger.</param>
public sealed partial class ConsignmentDeadlineRunner(IServiceScopeFactory scopes, ILogger<ConsignmentDeadlineRunner> logger)
{
    /// <summary>Alerts and invoices the expired lots of every company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lots invoiced.</returns>
    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        var invoiced = 0;
        foreach (var tenantId in await TenantsAsync(cancellationToken).ConfigureAwait(false))
        {
            var agreements = await InTenantAsync(tenantId, sender => sender.Send(new NotifyConsignmentDeadlinesCommand(), cancellationToken)).ConfigureAwait(false);
            foreach (var agreementId in agreements ?? [])
            {
                invoiced += await InTenantAsync(tenantId, sender => sender.Send(new InvoiceExpiredConsignmentLotsCommand(agreementId), cancellationToken)).ConfigureAwait(false);
            }
        }

        return invoiced;
    }

    [LoggerMessage(EventId = 6410, Level = LogLevel.Error, Message = "Consignment deadline enforcement of tenant {TenantId} failed")]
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

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "One company or agreement must not stop the others; the failure is logged.")]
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
