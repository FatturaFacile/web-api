// <copyright file="BulkRecordAdapter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The shared behaviour of the record adapters.</summary>
/// <typeparam name="T">The stored type.</typeparam>
/// <param name="repository">The repository.</param>
/// <param name="executor">The query executor.</param>
/// <param name="tenant">The tenant.</param>
public abstract class BulkRecordAdapter<T>(IRepository<T> repository, IQueryExecutor executor, ITenantProvider tenant) : IBulkRecordAdapter
    where T : class, IEntity, ITenantEntity
{
    /// <inheritdoc/>
    public abstract IReadOnlyList<string> Entities { get; }

    /// <inheritdoc/>
    public Type RecordType => typeof(T);

    /// <inheritdoc/>
    public abstract IReadOnlyList<string> ReferenceSuffixes { get; }

    /// <summary>Gets the records.</summary>
    protected IRepository<T> Repository => repository;

    /// <summary>Gets the query executor.</summary>
    protected IQueryExecutor Executor => executor;

    /// <inheritdoc/>
    public virtual string? Canonical(string column, string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    /// <inheritdoc/>
    public Task<IReadOnlyList<BulkRecord>> ListAsync(string entity, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return ListCoreAsync(entity, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyDictionary<string, Guid>> LookupAsync(CancellationToken cancellationToken)
    {
        // Lookups may point at global records too.
        var rows = await executor.ToListAsync(repository.Query().OrderBy(r => r.Id), cancellationToken).ConfigureAwait(false);
        var ids = new Dictionary<string, Guid>(StringComparer.Ordinal);
        foreach (var row in rows.OrderByDescending(r => r.TenantId is not null))
        {
            if (Label(row) is { } label)
            {
                _ = ids.TryAdd(label.Trim().ToUpperInvariant(), row.Id);
            }
        }

        return ids;
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyDictionary<Guid, string>> LabelsAsync(CancellationToken cancellationToken)
    {
        var rows = await executor.ToListAsync(repository.Query().OrderBy(r => r.Id), cancellationToken).ConfigureAwait(false);
        return rows.Where(r => Label(r) is not null).ToDictionary(r => r.Id, r => Label(r)!);
    }

    /// <inheritdoc/>
    public Task<Guid> CreateAsync(string entity, IReadOnlyDictionary<string, string?> values, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(values);
        return CreateCoreAsync(entity, values, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<BulkChange?> UpdateAsync(string entity, Guid id, IReadOnlyDictionary<string, string?> values, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(values);
        return UpdateCoreAsync(entity, id, values, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task RemoveAsync(Guid id, CancellationToken cancellationToken)
    {
        var record = await repository.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (record is not null && record.TenantId == tenant.TenantId)
        {
            EnsureRemovable(record);
            repository.Remove(record);
        }
    }

    /// <summary>Tells whether any of the columns changed.</summary>
    /// <param name="changed">The changed columns.</param>
    /// <param name="columns">The columns.</param>
    /// <returns>The answer.</returns>
    protected static bool Touches(IReadOnlySet<string> changed, params string[] columns)
    {
        ArgumentNullException.ThrowIfNull(changed);
        return columns.Any(changed.Contains);
    }

    /// <summary>Reads a value.</summary>
    /// <param name="values">The values.</param>
    /// <param name="column">The column.</param>
    /// <returns>The text, or null.</returns>
    protected static string? Text(IReadOnlyDictionary<string, string?> values, string column)
    {
        ArgumentNullException.ThrowIfNull(values);
        return values.GetValueOrDefault(column);
    }

    /// <summary>Reads a number.</summary>
    /// <param name="values">The values.</param>
    /// <param name="column">The column.</param>
    /// <returns>The number, or null.</returns>
    protected static decimal? Number(IReadOnlyDictionary<string, string?> values, string column) =>
        decimal.TryParse(Text(values, column), NumberStyles.Number, CultureInfo.InvariantCulture, out var number) ? number : null;

    /// <summary>Reads a flag.</summary>
    /// <param name="values">The values.</param>
    /// <param name="column">The column.</param>
    /// <param name="fallback">The value when empty.</param>
    /// <returns>The flag.</returns>
    protected static bool Flag(IReadOnlyDictionary<string, string?> values, string column, bool fallback) =>
        bool.TryParse(Text(values, column), out var flag) ? flag : fallback;

    /// <summary>Reads an id.</summary>
    /// <param name="values">The values.</param>
    /// <param name="column">The column.</param>
    /// <returns>The id, or null.</returns>
    protected static Guid? Id(IReadOnlyDictionary<string, string?> values, string column) =>
        Guid.TryParse(Text(values, column), out var id) ? id : null;

    /// <summary>Writes a number as stored text.</summary>
    /// <param name="value">The number.</param>
    /// <returns>The text.</returns>
    protected static string? Format(decimal? value) => value?.ToString("0.############", CultureInfo.InvariantCulture);

    /// <summary>Writes a flag as stored text.</summary>
    /// <param name="value">The flag.</param>
    /// <returns>The text.</returns>
    protected static string Format(bool value) => value ? "true" : "false";

    /// <summary>Gets the tenant owned records of an entity.</summary>
    /// <param name="query">The visible records.</param>
    /// <param name="entity">The entity key.</param>
    /// <returns>The query.</returns>
    protected virtual IQueryable<T> Restrict(IQueryable<T> query, string entity) => query;

    /// <summary>Refuses the removal of a protected record.</summary>
    /// <param name="record">The record.</param>
    protected virtual void EnsureRemovable(T record)
    {
    }

    /// <summary>Gets the label lookups match on.</summary>
    /// <param name="record">The record.</param>
    /// <returns>The label.</returns>
    protected virtual string? Label(T record) => null;

    /// <summary>Reads the values of a record.</summary>
    /// <param name="record">The record.</param>
    /// <returns>The values by column.</returns>
    [SuppressMessage("Design", "MA0016:Prefer using collection abstraction instead of implementation", Justification = "The base changes the returned values.")]
    protected abstract Dictionary<string, string?> Read(T record);

    /// <summary>Builds a new record from its mandatory values.</summary>
    /// <param name="entity">The entity key.</param>
    /// <param name="values">The values by column.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The record.</returns>
    protected abstract Task<T> NewAsync(string entity, IReadOnlyDictionary<string, string?> values, CancellationToken cancellationToken);

    /// <summary>Writes the changed columns through the domain methods.</summary>
    /// <param name="record">The record.</param>
    /// <param name="values">Every value of the record after the change.</param>
    /// <param name="changed">The changed columns.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    protected abstract Task ApplyAsync(T record, IReadOnlyDictionary<string, string?> values, IReadOnlySet<string> changed, CancellationToken cancellationToken);

    private static bool Same(string? stored, string? value) =>
        decimal.TryParse(stored, NumberStyles.Number, CultureInfo.InvariantCulture, out var left)
        && decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var right)
            ? left == right
            : string.Equals(stored, value, StringComparison.Ordinal);

    private IQueryable<T> Owned(string entity)
    {
        var tenantId = tenant.TenantId;
        return Restrict(repository.Query().Where(r => r.TenantId == tenantId), entity);
    }

    private async Task<IReadOnlyList<BulkRecord>> ListCoreAsync(string entity, CancellationToken cancellationToken)
    {
        var rows = await executor.ToListAsync(Owned(entity).OrderBy(r => r.Id), cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(r => new BulkRecord(r.Id, Read(r), (r as IAuditableEntity)?.UpdatedAt))];
    }

    private async Task<Guid> CreateCoreAsync(string entity, IReadOnlyDictionary<string, string?> values, CancellationToken cancellationToken)
    {
        var record = await NewAsync(entity, values, cancellationToken).ConfigureAwait(false);
        var changed = values.Where(p => p.Value is not null).Select(p => p.Key).ToHashSet(StringComparer.Ordinal);
        var merged = Read(record);
        foreach (var column in changed)
        {
            merged[column] = values[column];
        }

        await ApplyAsync(record, merged, changed, cancellationToken).ConfigureAwait(false);
        await repository.AddAsync(record, cancellationToken).ConfigureAwait(false);
        return record.Id;
    }

    private async Task<BulkChange?> UpdateCoreAsync(string entity, Guid id, IReadOnlyDictionary<string, string?> values, CancellationToken cancellationToken)
    {
        if (await executor.CountAsync(Owned(entity).Where(r => r.Id == id), cancellationToken).ConfigureAwait(false) == 0)
        {
            return null;
        }

        var record = await repository.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (record is null)
        {
            return null;
        }

        var current = Read(record);
        var before = new Dictionary<string, string?>(StringComparer.Ordinal);
        var after = new Dictionary<string, string?>(StringComparer.Ordinal);
        foreach (var (column, value) in values)
        {
            if (current.TryGetValue(column, out var stored) && !Same(Canonical(column, stored), Canonical(column, value)))
            {
                before[column] = stored;
                after[column] = value;
                current[column] = value;
            }
        }

        if (after.Count == 0)
        {
            return null;
        }

        await ApplyAsync(record, current, after.Keys.ToHashSet(StringComparer.Ordinal), cancellationToken).ConfigureAwait(false);
        return new BulkChange(before, after);
    }
}
