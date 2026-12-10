// <copyright file="InMemoryBackupRepository.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TenantBackups;

namespace FatturaFacile.UnitTests.Application.TenantBackups;

/// <summary>
/// A repository of backups that lives in a list.
/// </summary>
public sealed class InMemoryBackupRepository : IRepository<TenantBackup>
{
    public IList<TenantBackup> Items { get; } = [];

    public IQueryable<TenantBackup> Query() => Items.AsQueryable();

    public Task<TenantBackup?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(Items.FirstOrDefault(b => b.Id == id));

    public Task<IReadOnlyList<TenantBackup>> ListAsync(Expression<Func<TenantBackup, bool>>? predicate = null, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<TenantBackup> found = predicate is null ? [.. Items] : [.. Items.Where(predicate.Compile())];
        return Task.FromResult(found);
    }

    public Task<bool> AnyAsync(Expression<Func<TenantBackup, bool>> predicate, CancellationToken cancellationToken = default) =>
        Task.FromResult(Items.Any(predicate.Compile()));

    public Task<int> CountAsync(Expression<Func<TenantBackup, bool>>? predicate = null, CancellationToken cancellationToken = default) =>
        Task.FromResult(predicate is null ? Items.Count : Items.Count(predicate.Compile()));

    public Task AddAsync(TenantBackup entity, CancellationToken cancellationToken = default)
    {
        Items.Add(entity);
        return Task.CompletedTask;
    }

    public void Update(TenantBackup entity)
    {
    }

    public void Remove(TenantBackup entity) => _ = Items.Remove(entity);
}
