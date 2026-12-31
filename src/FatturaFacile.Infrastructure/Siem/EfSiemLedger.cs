// <copyright file="EfSiemLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Siem;
using FatturaFacile.Domain.Siem;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Infrastructure.Siem;

/// <summary><see cref="ISiemLedger"/> over a dedicated EF Core scope per operation.</summary>
/// <param name="scopes">The scope factory.</param>
public sealed class EfSiemLedger(IServiceScopeFactory scopes) : ISiemLedger
{
    private const int MaxAttempts = 6;

    /// <inheritdoc/>
    public Task<T> AppendAsync<T>(T record, CancellationToken cancellationToken)
        where T : ChainedRecord
    {
        ArgumentNullException.ThrowIfNull(record);
        return AppendCoreAsync(record, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<T>> ReadChainAsync<T>(Guid tenantId, long afterSequence, int take, CancellationToken cancellationToken)
        where T : ChainedRecord =>
        ReadAsync<IReadOnlyList<T>>(async db => await AllTenants<T>(db)
            .Where(r => r.TenantId == tenantId && r.ChainSequence > afterSequence)
            .OrderBy(r => r.ChainSequence)
            .Take(take)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false));

    /// <inheritdoc/>
    public Task<int> CountFailuresByAddressAsync(string ipAddress, DateTime since, CancellationToken cancellationToken) =>
        ReadAsync(db => Failures(db, since).CountAsync(l => l.IpAddress == ipAddress, cancellationToken));

    /// <inheritdoc/>
    public Task<int> CountFailuresByAccountAsync(Guid? userId, string? maskedEmail, DateTime since, CancellationToken cancellationToken) =>
        ReadAsync(db => userId is not null
            ? Failures(db, since).CountAsync(l => l.UserId == userId, cancellationToken)
            : Failures(db, since).CountAsync(l => l.EmailAttempted == maskedEmail, cancellationToken));

    /// <inheritdoc/>
    public Task<UserAccessLog?> LastLocatedSignInAsync(Guid userId, DateTime since, Guid exceptId, CancellationToken cancellationToken) =>
        ReadAsync(db => AllTenants<UserAccessLog>(db)
            .Where(l => l.UserId == userId && l.EventType == AccessEventTypes.LoginSuccess)
            .Where(l => l.GeoLatitude != null && l.Id != exceptId && l.OccurredAt >= since)
            .OrderByDescending(l => l.OccurredAt)
            .FirstOrDefaultAsync(cancellationToken));

    /// <inheritdoc/>
    public Task AddErrorsAsync(IReadOnlyList<TechnicalErrorLog> errors, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(errors);
        return ReadAsync(async db =>
        {
            db.Set<TechnicalErrorLog>().AddRange(errors);
            return await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        });
    }

    private static IQueryable<T> AllTenants<T>(ApplicationDbContext db)
        where T : class =>
        db.Set<T>().IgnoreQueryFilters([QueryFilterNames.Tenant]).AsNoTracking();

    private static IQueryable<UserAccessLog> Failures(ApplicationDbContext db, DateTime since) => AllTenants<UserAccessLog>(db)
        .Where(l => (l.EventType == AccessEventTypes.LoginFailed || l.EventType == AccessEventTypes.MfaChallengeFailed) && l.OccurredAt >= since);

    private static async Task<bool> TryAppendAsync<T>(ApplicationDbContext db, string key, T record, bool canRetry, CancellationToken cancellationToken)
        where T : ChainedRecord
    {
        var tail = await AllTenants<T>(db)
            .Where(r => r.ChainKey == key)
            .OrderByDescending(r => r.ChainSequence)
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);
        record.Seal(tail?.ChainSequence ?? 0, tail?.ImmutableHash ?? ChainedRecord.Genesis);
        var entry = db.Set<T>().Add(record);
        try
        {
            _ = await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return true;
        }
        catch (DbUpdateException) when (canRetry)
        {
            // Another writer took the position: retry on the new tail.
            entry.State = EntityState.Detached;
            return false;
        }
    }

    private async Task<TResult> ReadAsync<TResult>(Func<ApplicationDbContext, Task<TResult>> work)
    {
        var scope = scopes.CreateAsyncScope();
        await using (scope.ConfigureAwait(false))
        {
            using var global = scope.ServiceProvider.GetRequiredService<ITenantProvider>().BeginGlobalScope();
            return await work(scope.ServiceProvider.GetRequiredService<ApplicationDbContext>()).ConfigureAwait(false);
        }
    }

    private Task<T> AppendCoreAsync<T>(T record, CancellationToken cancellationToken)
        where T : ChainedRecord =>
        ReadAsync(async db =>
        {
            var key = record.TenantId?.ToString("D", System.Globalization.CultureInfo.InvariantCulture) ?? ChainedRecord.GlobalChain;
            var attempt = 1;
            while (!await TryAppendAsync(db, key, record, attempt < MaxAttempts, cancellationToken).ConfigureAwait(false))
            {
                attempt++;
            }

            return record;
        });
}
