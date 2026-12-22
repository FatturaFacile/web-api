// <copyright file="EfAssistantReadOnlyRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Assistant;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Assistant;

/// <summary>
/// Runs an assistant catalogue query inside a read-only database transaction and always rolls it back.
/// PostgreSQL sets READ ONLY and a 5-second statement timeout; SQLite sets PRAGMA query_only = ON.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class EfAssistantReadOnlyRunner(ApplicationDbContext context) : IAssistantReadOnlyRunner
{
    /// <inheritdoc/>
    public Task<TResult> RunAsync<TResult>(Func<CancellationToken, Task<TResult>> query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        return RunCoreAsync(query, cancellationToken);
    }

    private async Task<TResult> RunCoreAsync<TResult>(Func<CancellationToken, Task<TResult>> query, CancellationToken cancellationToken)
    {
        var isSqlite = context.Database.IsSqlite();
        var isPostgres = context.Database.IsNpgsql();

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (isPostgres)
            {
                _ = await context.Database.ExecuteSqlRawAsync("SET TRANSACTION READ ONLY", cancellationToken).ConfigureAwait(false);
                _ = await context.Database.ExecuteSqlRawAsync("SET LOCAL statement_timeout = 5000", cancellationToken).ConfigureAwait(false);
            }
            else if (isSqlite)
            {
                _ = await context.Database.ExecuteSqlRawAsync("PRAGMA query_only = ON", cancellationToken).ConfigureAwait(false);
            }

            return await query(cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            if (isSqlite)
            {
                _ = await context.Database.ExecuteSqlRawAsync("PRAGMA query_only = OFF", CancellationToken.None).ConfigureAwait(false);
            }

            await transaction.RollbackAsync(CancellationToken.None).ConfigureAwait(false);
        }
    }
}
