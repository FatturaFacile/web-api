// <copyright file="VendorRatingRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.SupplierPortals;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Api.SupplierPortals;

/// <summary>Rates the suppliers of every tenant, each in its own scope; one that fails does not stop the others.</summary>
/// <param name="scopes">The scope factory.</param>
/// <param name="logger">The logger.</param>
public sealed partial class VendorRatingRunner(IServiceScopeFactory scopes, ILogger<VendorRatingRunner> logger)
{
    /// <summary>Processes every tenant.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The snapshots written per tenant processed successfully.</returns>
    public async Task<IReadOnlyDictionary<Guid, int>> RunAsync(CancellationToken cancellationToken)
    {
        var written = new Dictionary<Guid, int>();
        foreach (var tenantId in await TenantsAsync(cancellationToken).ConfigureAwait(false))
        {
            if (await ProcessAsync(tenantId, cancellationToken).ConfigureAwait(false) is { } count)
            {
                written[tenantId] = count;
            }
        }

        return written;
    }

    [LoggerMessage(EventId = 2820, Level = LogLevel.Information, Message = "Vendor ratings of tenant {TenantId}: {Written} written")]
    private static partial void LogWritten(ILogger logger, Guid tenantId, int written);

    [LoggerMessage(EventId = 2821, Level = LogLevel.Error, Message = "Vendor ratings of tenant {TenantId} failed")]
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

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "One tenant must not stop the others; the failure is logged.")]
    private async Task<int?> ProcessAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        try
        {
            var scope = scopes.CreateAsyncScope();
            await using (scope.ConfigureAwait(false))
            {
                scope.ServiceProvider.GetRequiredService<ITenantProvider>().SetTenant(tenantId);
                var count = await scope.ServiceProvider.GetRequiredService<ISender>().Send(new CaptureScheduledVendorRatingsCommand(), cancellationToken).ConfigureAwait(false);
                LogWritten(logger, tenantId, count);
                return count;
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            LogFailed(logger, exception, tenantId);
            return null;
        }
    }
}
