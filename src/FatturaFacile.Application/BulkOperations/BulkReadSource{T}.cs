// <copyright file="BulkReadSource{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The shared behaviour of the sources of entities that are only exported and audited.</summary>
/// <typeparam name="T">The stored type.</typeparam>
/// <param name="repository">The repository.</param>
/// <param name="executor">The query executor.</param>
/// <param name="tenant">The tenant.</param>
public abstract class BulkReadSource<T>(IRepository<T> repository, IQueryExecutor executor, ITenantProvider tenant) : IBulkExportSource
    where T : class, IEntity, ITenantEntity
{
    /// <inheritdoc/>
    public abstract IReadOnlyList<string> Entities { get; }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<BulkRecord>> ListAsync(string entity, CancellationToken cancellationToken)
    {
        var tenantId = tenant.TenantId;
        var query = Restrict(repository.Query().Where(r => r.TenantId == tenantId)).OrderBy(r => r.Id);
        var rows = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(r => new BulkRecord(r.Id, Read(r), (r as IAuditableEntity)?.UpdatedAt))];
    }

    /// <summary>Limits the records to what the caller may see.</summary>
    /// <param name="query">The records of the tenant.</param>
    /// <returns>The query.</returns>
    protected virtual IQueryable<T> Restrict(IQueryable<T> query) => query;

    /// <summary>Reads the values of a record.</summary>
    /// <param name="record">The record.</param>
    /// <returns>The values by column.</returns>
    protected abstract IReadOnlyDictionary<string, string?> Read(T record);
}
