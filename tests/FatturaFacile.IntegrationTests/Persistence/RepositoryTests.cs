// <copyright file="RepositoryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Infrastructure.Persistence.Repositories;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class RepositoryTests
{
    [Fact]
    public async Task Repository_SupportsTheFullCrudCycle()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        await using var scope = db.CreateScope();
        using var global = scope.ServiceProvider.GetRequiredService<ITenantProvider>().BeginGlobalScope();
        var repository = scope.ServiceProvider.GetRequiredService<IRepository<Tenant>>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        var tenant = new Tenant("Repo", "Repo SA");
        await repository.AddAsync(tenant);
        await unitOfWork.SaveChangesAsync();

        Assert.NotNull(await repository.GetByIdAsync(tenant.Id));
        Assert.True(await repository.AnyAsync(t => t.Name == "Repo"));
        Assert.Equal(1, await repository.CountAsync(t => t.Name == "Repo"));
        Assert.True(await repository.CountAsync() >= 1);
        Assert.Single(await repository.ListAsync(t => t.Name == "Repo"));
        Assert.NotEmpty(await repository.ListAsync());
        Assert.Contains(repository.Query(), t => t.Id == tenant.Id);

        tenant.Rename("Repo 2", "Repo 2 SA");
        repository.Update(tenant);
        await unitOfWork.SaveChangesAsync();
        Assert.Equal("Repo 2", (await repository.GetByIdAsync(tenant.Id))!.Name);

        repository.Remove(tenant);
        await unitOfWork.SaveChangesAsync();
        Assert.Null(await repository.GetByIdAsync(tenant.Id));
    }

    [Fact]
    public async Task Repository_RejectsNullArguments()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        await using var scope = db.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IRepository<Tenant>>();

        await Assert.ThrowsAsync<ArgumentNullException>(() => repository.AddAsync(null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => repository.AnyAsync(null!));
        Assert.Throws<ArgumentNullException>(() => repository.Update(null!));
        Assert.Throws<ArgumentNullException>(() => repository.Remove(null!));
    }

    [Fact]
    public async Task UnitOfWork_CommitsAndRollsBackTransactions()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        await using var scope = db.CreateScope();
        using var global = scope.ServiceProvider.GetRequiredService<ITenantProvider>().BeginGlobalScope();
        var repository = scope.ServiceProvider.GetRequiredService<IRepository<Tenant>>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        Assert.False(unitOfWork.HasActiveTransaction);
        var rolledBack = new Tenant("Rollback", "Rollback SA");
        await using (var transaction = await unitOfWork.BeginTransactionAsync())
        {
            Assert.True(unitOfWork.HasActiveTransaction);
            await repository.AddAsync(rolledBack);
            await unitOfWork.SaveChangesAsync();
            await transaction.RollbackAsync();
        }

        var committed = new Tenant("Commit", "Commit SA");
        await using (var transaction = await unitOfWork.BeginTransactionAsync())
        {
            await repository.AddAsync(committed);
            await unitOfWork.SaveChangesAsync();
            await transaction.CommitAsync();
        }

        Assert.False(unitOfWork.HasActiveTransaction);
        Assert.False(await repository.AnyAsync(t => t.Id == rolledBack.Id));
        Assert.True(await repository.AnyAsync(t => t.Id == committed.Id));
    }

    [Fact]
    public async Task QueryExecutor_MaterializesEfAndInMemoryQueries()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        await using var scope = db.CreateScope();
        var executor = scope.ServiceProvider.GetRequiredService<IQueryExecutor>();
        var repository = scope.ServiceProvider.GetRequiredService<IRepository<ModulePermission>>();
        var inMemory = new[] { 3, 1, 2 }.AsQueryable();

        Assert.True(await executor.CountAsync(repository.Query(), CancellationToken.None) > 0);
        Assert.NotEmpty(await executor.ToListAsync(repository.Query().Take(2), CancellationToken.None));
        Assert.Equal(3, await executor.CountAsync(inMemory, CancellationToken.None));
        Assert.Equal([3, 1, 2], await executor.ToListAsync(inMemory, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new EfQueryExecutor().CountAsync<int>(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new EfQueryExecutor().ToListAsync<int>(null!, CancellationToken.None));
    }
}
