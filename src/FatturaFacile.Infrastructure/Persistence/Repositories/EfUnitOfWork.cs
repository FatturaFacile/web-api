// <copyright file="EfUnitOfWork.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FatturaFacile.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF Core implementation of <see cref="IUnitOfWork"/> over <see cref="ApplicationDbContext"/>.
/// </summary>
/// <param name="context">The context.</param>
public sealed class EfUnitOfWork(ApplicationDbContext context) : IUnitOfWork
{
    /// <summary>
    /// The extended SQLite result code of a unique index violation.
    /// </summary>
    private const int SqliteConstraintUnique = 2067;

    /// <summary>
    /// The extended SQLite result code of a primary key violation.
    /// </summary>
    private const int SqliteConstraintPrimaryKey = 1555;

    /// <summary>
    /// The code of the conflict raised when an optimistic concurrency token no longer matches the stored row.
    /// </summary>
    private const string ConcurrentUpdateCode = "concurrent_update";

    /// <inheritdoc/>
    public bool HasActiveTransaction => context.Database.CurrentTransaction is not null;

    /// <inheritdoc/>
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => SaveCoreAsync(cancellationToken);

    /// <inheritdoc/>
    [SuppressMessage("IDisposableAnalyzers.Correctness", "IDISP001:Dispose created", Justification = "Ownership of the transaction is transferred to the returned wrapper.")]
    public async Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        return new EfUnitOfWorkTransaction(transaction);
    }

    /// <inheritdoc/>
    public void DiscardChanges() => context.ChangeTracker.Clear();

    /// <summary>
    /// Tells whether the data store refused a save because of a unique index or primary key.
    /// </summary>
    /// <param name="exception">The failed save.</param>
    /// <returns><see langword="true"/> for a unique violation of SQLite or PostgreSQL.</returns>
    private static bool IsUniqueViolation(DbUpdateException exception) => exception.InnerException switch
    {
        SqliteException sqlite => sqlite.SqliteExtendedErrorCode is SqliteConstraintUnique or SqliteConstraintPrimaryKey,
        PostgresException postgres => string.Equals(postgres.SqlState, PostgresErrorCodes.UniqueViolation, StringComparison.Ordinal),
        _ => false,
    };

    /// <summary>
    /// Tells whether a lost update is a posting into a period that changed meanwhile: a posting advances the counter of its period,
    /// so a conflict on it means the period was closed or locked in between.
    /// </summary>
    /// <param name="exception">The concurrency conflict.</param>
    /// <returns><see langword="true"/> when the posting lost against a lock.</returns>
    private static bool IsPostingIntoLockedPeriod(DbUpdateConcurrencyException exception) =>
        exception.Entries.Any(e => e.Entity is FiscalPeriod && e.Property(nameof(FiscalPeriod.PostingSequence)).IsModified);

    [SuppressMessage("Design", "MA0054:Embed the caught exception as innerException", Justification = "The period.locked code must reach the caller; the provider exception says nothing it may see.")]
    private async Task<int> SaveCoreAsync(CancellationToken cancellationToken)
    {
        try
        {
            return await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (DbUpdateConcurrencyException exception) when (IsPostingIntoLockedPeriod(exception))
        {
            context.ChangeTracker.Clear();
            throw new PeriodLockedException("The accounting period was closed or locked while posting to it.");
        }
        catch (DbUpdateConcurrencyException)
        {
            context.ChangeTracker.Clear();
            throw new ConflictException(ConcurrentUpdateCode, "The record was changed by someone else. Reload it and try again.");
        }
        catch (DbUpdateException exception) when (IsUniqueViolation(exception))
        {
            context.ChangeTracker.Clear();
            throw new UniqueConstraintViolationException("The record already exists.", exception);
        }
    }
}
