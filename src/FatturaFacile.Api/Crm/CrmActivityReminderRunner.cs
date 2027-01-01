// <copyright file="CrmActivityReminderRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Activities;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Api.Crm;

/// <summary>Sends the activity reminders company by company.</summary>
/// <param name="scopes">The service scopes.</param>
/// <param name="logger">The logger.</param>
public sealed partial class CrmActivityReminderRunner(IServiceScopeFactory scopes, ILogger<CrmActivityReminderRunner> logger)
{
    /// <summary>Sends the due reminders of every company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reminders sent.</returns>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "One company must not stop the others; the failure is logged.")]
    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        var sent = 0;
        foreach (var tenantId in await TenantsAsync(cancellationToken).ConfigureAwait(false))
        {
            try
            {
                var scope = scopes.CreateAsyncScope();
                await using (scope.ConfigureAwait(false))
                {
                    scope.ServiceProvider.GetRequiredService<ITenantProvider>().SetTenant(tenantId);
                    sent += await scope.ServiceProvider.GetRequiredService<ISender>().Send(new SendCrmActivityRemindersCommand(), cancellationToken).ConfigureAwait(false);
                }
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                LogFailed(logger, exception, tenantId);
            }
        }

        return sent;
    }

    [LoggerMessage(EventId = 7310, Level = LogLevel.Error, Message = "Activity reminders of tenant {TenantId} failed")]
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
}
