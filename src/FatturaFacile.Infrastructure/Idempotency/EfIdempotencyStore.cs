// <copyright file="EfIdempotencyStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Idempotency;

/// <summary>
/// <see cref="IIdempotencyStore"/> on "idempotency_keys". Each operation uses its own short-lived context, so the
/// records are written immediately and never mixed with the tracked changes of the request. Response bodies can carry
/// one-time secrets (webhook secrets, SCIM tokens, recovery codes, authenticator keys), so every body is encrypted at
/// rest; the callers only ever see the readable value.
/// </summary>
/// <param name="contextFactory">The context factory.</param>
/// <param name="secrets">The protector of the stored bodies.</param>
public sealed class EfIdempotencyStore(IDbContextFactory<ApplicationDbContext> contextFactory, ISecretProtector secrets) : IIdempotencyStore
{
    /// <summary>
    /// The marker of an encrypted body. A body without it was stored before encryption and expires within 24 hours.
    /// </summary>
    public const string ProtectedPrefix = "dp1:";

    /// <inheritdoc/>
    public async Task<IdempotencyRecord?> FindAsync(Guid userId, string key, CancellationToken cancellationToken)
    {
        var context = await contextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        await using (context.ConfigureAwait(false))
        {
            var record = await context.IdempotencyRecords
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.UserId == userId && r.Key == key, cancellationToken)
                .ConfigureAwait(false);
            if (record?.ResponseBody?.StartsWith(ProtectedPrefix, StringComparison.Ordinal) == true)
            {
                record.ReplaceResponseBody(secrets.Unprotect(record.ResponseBody[ProtectedPrefix.Length..]));
            }

            return record;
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
            var body = record.ResponseBody;
            if (!string.IsNullOrEmpty(body))
            {
                record.ReplaceResponseBody(ProtectedPrefix + secrets.Protect(body));
            }

            try
            {
                _ = context.IdempotencyRecords.Update(record);
                _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                record.ReplaceResponseBody(body);
            }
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
