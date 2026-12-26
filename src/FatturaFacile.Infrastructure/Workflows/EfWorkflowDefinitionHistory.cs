// <copyright file="EfWorkflowDefinitionHistory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Workflows;
using FatturaFacile.Domain.Workflows;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Workflows;

/// <summary>Reads that look past the soft-delete or company filter; the tenant filter always stays on.</summary>
/// <param name="context">The database context.</param>
public sealed class EfWorkflowDefinitionHistory(ApplicationDbContext context) : IWorkflowDefinitionHistory
{
    /// <inheritdoc/>
    public async Task<int> LatestVersionAsync(string code, CancellationToken cancellationToken) =>
        await context.Set<WorkflowDefinition>()
            .IgnoreQueryFilters([QueryFilterNames.SoftDelete])
            .Where(d => d.Code == code)
            .MaxAsync(d => (int?)d.Version, cancellationToken)
            .ConfigureAwait(false) ?? 0;

    /// <inheritdoc/>
    public async Task<IReadOnlyList<WorkflowDefinition>> ListIncludingDeletedAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken) =>
        await context.Set<WorkflowDefinition>()
            .AsNoTracking()
            .IgnoreQueryFilters([QueryFilterNames.SoftDelete])
            .Where(d => ids.Contains(d.Id))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

    /// <inheritdoc/>
    public Task<bool> HasPendingInstancesAsync(Guid definitionId, CancellationToken cancellationToken) =>
        context.Set<WorkflowInstance>()
            .IgnoreQueryFilters([QueryFilterNames.Company])
            .AnyAsync(i => i.WorkflowDefinitionId == definitionId && i.Status == WorkflowInstanceStatuses.Pending, cancellationToken);
}
