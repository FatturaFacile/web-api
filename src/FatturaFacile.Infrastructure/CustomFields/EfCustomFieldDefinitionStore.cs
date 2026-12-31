// <copyright file="EfCustomFieldDefinitionStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CustomFields;
using FatturaFacile.Domain.CustomFields;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.CustomFields;

/// <summary>Reads definitions, lifting the soft delete filter (never the tenant filter) for the archived ones.</summary>
/// <param name="context">The database context.</param>
public sealed class EfCustomFieldDefinitionStore(ApplicationDbContext context) : ICustomFieldDefinitionStore
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<CustomFieldDefinition>> ListAsync(string? entityType, bool withArchived, CancellationToken cancellationToken)
    {
        var query = Query(withArchived);
        if (entityType is not null)
        {
            query = query.Where(d => d.EntityType == entityType);
        }

        return await query.OrderBy(d => d.EntityType).ThenBy(d => d.Position).ThenBy(d => d.Id).ToListAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<CustomFieldDefinition?> FindAsync(Guid id, bool withArchived, CancellationToken cancellationToken) =>
        Query(withArchived).FirstOrDefaultAsync(d => d.Id == id, cancellationToken);

    private IQueryable<CustomFieldDefinition> Query(bool withArchived) =>
        withArchived
            ? context.CustomFieldDefinitions.IgnoreQueryFilters([QueryFilterNames.SoftDelete])
            : context.CustomFieldDefinitions;
}
