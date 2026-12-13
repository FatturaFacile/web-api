// <copyright file="DesktopLedgerUnitOfWork.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Accounting;

/// <summary>
/// The unit of work of the module ledger on the offline desktop database: it saves the same context the legacy desktop unit of work
/// saves, so what a module posting and a legacy handler changed in one request is stored together.
/// </summary>
/// <param name="context">The desktop database context.</param>
public sealed class DesktopLedgerUnitOfWork(FatturaFacileDbContext context) : IUnitOfWork
{
    private const int SqliteConstraintUnique = 2067;

    private const int SqliteConstraintPrimaryKey = 1555;

    /// <inheritdoc/>
    public bool HasActiveTransaction => context.Database.CurrentTransaction is not null;

    /// <inheritdoc/>
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => SaveCoreAsync(cancellationToken);

    /// <inheritdoc/>
    public void DiscardChanges() => context.ChangeTracker.Clear();

    /// <inheritdoc/>
    [SuppressMessage("IDisposableAnalyzers.Correctness", "IDISP001:Dispose created", Justification = "Ownership of the transaction is transferred to the returned wrapper.")]
    public async Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        return new EfUnitOfWorkTransaction(transaction);
    }

    private static bool IsUniqueViolation(DbUpdateException exception) =>
        exception.InnerException is SqliteException { SqliteExtendedErrorCode: SqliteConstraintUnique or SqliteConstraintPrimaryKey };

    private async Task<int> SaveCoreAsync(CancellationToken cancellationToken)
    {
        try
        {
            return await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (DbUpdateException exception) when (IsUniqueViolation(exception))
        {
            context.ChangeTracker.Clear();
            throw new UniqueConstraintViolationException("The record already exists.", exception);
        }
    }
}
