// <copyright file="UnitOfWorkFailureTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.Repositories;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace FatturaFacile.IntegrationTests.Persistence;

/// <summary>
/// The failures of a save that become conflicts, and those that do not.
/// </summary>
public sealed class UnitOfWorkFailureTests
{
    [Fact]
    public async Task OnlyConcurrencyAndUniqueViolations_AreTranslated()
    {
        await using var db = await SqliteTestDatabase.CreateAsync(initialize: false);

        _ = await Assert.ThrowsAsync<ConflictException>(() => SaveAsync(db, new DbUpdateConcurrencyException("stale")));
        _ = await Assert.ThrowsAsync<UniqueConstraintViolationException>(() => SaveAsync(db, Wrap(new PostgresException("duplicate", "ERROR", "ERROR", PostgresErrorCodes.UniqueViolation))));
        _ = await Assert.ThrowsAsync<UniqueConstraintViolationException>(() => SaveAsync(db, Wrap(new SqliteException("duplicate key", 19, 1555))));
        _ = await Assert.ThrowsAsync<DbUpdateException>(() => SaveAsync(db, Wrap(new PostgresException("missing", "ERROR", "ERROR", PostgresErrorCodes.ForeignKeyViolation))));
        _ = await Assert.ThrowsAsync<DbUpdateException>(() => SaveAsync(db, Wrap(new SqliteException("foreign key", 19, 787))));
        _ = await Assert.ThrowsAsync<DbUpdateException>(() => SaveAsync(db, Wrap(new InvalidOperationException("other"))));
    }

    private static DbUpdateException Wrap(Exception inner) => new("save failed", inner);

    private static async Task SaveAsync(SqliteTestDatabase db, Exception failure)
    {
        await using var scope = db.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        context.SavingChanges += (_, _) => throw failure;
        _ = await new EfUnitOfWork(context).SaveChangesAsync();
    }
}
