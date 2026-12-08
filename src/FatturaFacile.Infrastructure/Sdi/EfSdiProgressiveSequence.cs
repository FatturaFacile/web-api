// <copyright file="EfSdiProgressiveSequence.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sdi;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Sdi;

/// <summary>
/// <see cref="ISdiProgressiveSequence"/> over "tenants.sdi_file_counter", kept aligned with the counter of the SDI
/// configuration when the tenant has one. The first statement is an "UPDATE" of the tenant row, which locks it until the
/// transaction of the caller ends: progressives are handed out one at a time and a rollback gives them back.
/// </summary>
/// <param name="context">The context.</param>
public sealed class EfSdiProgressiveSequence(ApplicationDbContext context) : ISdiProgressiveSequence
{
    /// <inheritdoc/>
    public async Task<int> NextAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var tenant = TenantRow(tenantId);
        _ = await tenant
            .ExecuteUpdateAsync(set => set.SetProperty(t => t.SdiFileCounter, t => t.SdiFileCounter + 1), cancellationToken)
            .ConfigureAwait(false);
        var counter = await tenant.AsNoTracking().Select(t => t.SdiFileCounter).SingleAsync(cancellationToken).ConfigureAwait(false);

        var configuration = context.Set<SdiConfiguration>().IgnoreQueryFilters().Where(c => c.TenantId == tenantId);
        var configured = await configuration.AsNoTracking()
            .Select(c => (int?)c.ProgressivoInvioCounter)
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);
        var next = Math.Max(counter, (configured ?? 0) + 1);
        if (next > SdiFileNames.MaximumProgressive)
        {
            throw new BusinessRuleViolationException("sdi_progressive_exhausted", "No SDI file progressive is left for this company.");
        }

        if (next != counter)
        {
            _ = await tenant.ExecuteUpdateAsync(set => set.SetProperty(t => t.SdiFileCounter, next), cancellationToken).ConfigureAwait(false);
        }

        if (configured is not null)
        {
            _ = await configuration
                .ExecuteUpdateAsync(set => set.SetProperty(c => c.ProgressivoInvioCounter, next), cancellationToken)
                .ConfigureAwait(false);
        }

        return next;
    }

    /// <inheritdoc/>
    public Task LockAsync(Guid tenantId, CancellationToken cancellationToken) =>
        TenantRow(tenantId).ExecuteUpdateAsync(set => set.SetProperty(t => t.SdiFileCounter, t => t.SdiFileCounter), cancellationToken);

    private IQueryable<Tenant> TenantRow(Guid tenantId) => context.Set<Tenant>().IgnoreQueryFilters().Where(t => t.Id == tenantId);
}
