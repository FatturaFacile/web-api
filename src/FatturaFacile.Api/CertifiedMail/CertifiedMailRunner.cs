// <copyright file="CertifiedMailRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.CertifiedMail;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Api.CertifiedMail;

/// <summary>
/// Reads the due mailboxes, escalates the acts nobody took charge of and follows the preservation, one company at a time.
/// </summary>
/// <param name="scopes">The service scopes.</param>
/// <param name="logger">The log.</param>
public sealed partial class CertifiedMailRunner(IServiceScopeFactory scopes, ILogger<CertifiedMailRunner> logger)
{
    /// <summary>Runs every company once.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of messages escalated.</returns>
    public async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        var escalated = 0;
        foreach (var tenantId in await TenantsAsync(cancellationToken).ConfigureAwait(false))
        {
            var due = await ExecuteAsync(tenantId, sender => sender.Send(new ListDueMailboxesQuery(), cancellationToken)).ConfigureAwait(false);
            foreach (var account in due ?? [])
            {
                _ = await ExecuteAsync(tenantId, sender => sender.Send(new SyncAccountCommand(account), cancellationToken)).ConfigureAwait(false);
            }

            escalated += await ExecuteAsync(tenantId, sender => sender.Send(new EscalateCertifiedMessagesCommand(), cancellationToken)).ConfigureAwait(false);
            _ = await ExecuteAsync(tenantId, sender => sender.Send(new SyncPreservationStatesCommand(), cancellationToken)).ConfigureAwait(false);
        }

        return escalated;
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Certified mail run of tenant {TenantId} failed")]
    private static partial void LogFailed(ILogger logger, Exception exception, Guid tenantId);

    private async Task<List<Guid>> TenantsAsync(CancellationToken cancellationToken)
    {
        var scope = scopes.CreateAsyncScope();
        await using (scope.ConfigureAwait(false))
        {
            var provider = scope.ServiceProvider.GetRequiredService<ITenantProvider>();
            using var global = provider.BeginGlobalScope();
            var tenants = await scope.ServiceProvider.GetRequiredService<IRepository<Tenant>>().ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
            return [.. tenants.Select(t => t.Id)];
        }
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "One mailbox or company must not stop the others; the failure is logged.")]
    private async Task<T?> ExecuteAsync<T>(Guid tenantId, Func<ISender, Task<T>> work)
    {
        try
        {
            var scope = scopes.CreateAsyncScope();
            await using (scope.ConfigureAwait(false))
            {
                scope.ServiceProvider.GetRequiredService<ITenantProvider>().SetTenant(tenantId);
                return await work(scope.ServiceProvider.GetRequiredService<ISender>()).ConfigureAwait(false);
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            LogFailed(logger, exception, tenantId);
            return default;
        }
    }
}
