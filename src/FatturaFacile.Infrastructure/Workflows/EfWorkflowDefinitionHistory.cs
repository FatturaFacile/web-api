// <copyright file="EfWorkflowDefinitionHistory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Workflows;
using FatturaFacile.Domain.Workflows;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Workflows;

/// <summary>Reads the version history of a workflow code, archived versions included, within the current company.</summary>
/// <param name="context">The database.</param>
public sealed class EfWorkflowDefinitionHistory(ApplicationDbContext context) : IWorkflowDefinitionHistory
{
    /// <inheritdoc/>
    public async Task<int> LatestVersionAsync(string code, CancellationToken cancellationToken) =>
        await context.Set<WorkflowDefinition>()
            .IgnoreQueryFilters([QueryFilterNames.SoftDelete])
            .Where(d => d.Code == code)
            .MaxAsync(d => (int?)d.Version, cancellationToken)
            .ConfigureAwait(false) ?? 0;
}
