// <copyright file="EfIdempotencyStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Idempotency;

/// <summary>
/// <see cref="IIdempotencyStore"/> on "idempotency_keys". Each operation uses its own short-lived context, so the
/// records are written immediately and never mixed with the tracked changes of the request.
/// </summary>
/// <param name="contextFactory">The context factory.</param>
public sealed class EfIdempotencyStore(IDbContextFactory<ApplicationDbContext> contextFactory) : IIdempotencyStore
{
    /// <inheritdoc/>
    public async Task<IdempotencyRecord?> FindAsync(Guid userId, string key, CancellationToken cancellationToken)
    {
        var context = await contextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        await using (context.ConfigureAwait(false))
        {
            return await context.IdempotencyRecords
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.UserId == userId && r.Key == key, cancellationToken)
                .ConfigureAwait(false);
        }
    }

    /// <inheritdoc/>
    public Task<bool> TryBeginAsync(IdempotencyRecord record, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        return TryBeginCoreAsync(record, cancellationToken);
    }

    /// <inheritdoc/>
    public Task CompleteAsync(IdempotencyRecord record, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        return CompleteCoreAsync(record, cancellationToken);
    }

    /// <inheritdoc/>
    public Task RemoveAsync(IdempotencyRecord record, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        return RemoveCoreAsync(record, cancellationToken);
    }

    private async Task<bool> TryBeginCoreAsync(IdempotencyRecord record, CancellationToken cancellationToken)
    {
        var context = await contextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        await using (context.ConfigureAwait(false))
        {
            _ = context.IdempotencyRecords.Add(record);
            try
            {
                _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                return true;
            }
            catch (DbUpdateException)
            {
                return false;
            }
        }
    }

    private async Task CompleteCoreAsync(IdempotencyRecord record, CancellationToken cancellationToken)
    {
        var context = await contextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        await using (context.ConfigureAwait(false))
        {
            _ = context.IdempotencyRecords.Update(record);
            _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task RemoveCoreAsync(IdempotencyRecord record, CancellationToken cancellationToken)
    {
        var context = await contextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        await using (context.ConfigureAwait(false))
        {
            _ = await context.IdempotencyRecords
                .Where(r => r.Id == record.Id)
                .ExecuteDeleteAsync(cancellationToken)
                .ConfigureAwait(false);
        }
    }
}
