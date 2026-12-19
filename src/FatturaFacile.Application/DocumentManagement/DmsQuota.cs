// <copyright file="DmsQuota.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>The storage quota of a company.</summary>
/// <param name="versions">The versions.</param>
/// <param name="settings">The storage settings.</param>
/// <param name="executor">The query executor.</param>
public sealed class DmsQuota(IRepository<DmsDocumentVersion> versions, IRepository<DmsStorageSetting> settings, IQueryExecutor executor)
{
    /// <summary>The quota of a company that has none set: 5 GiB.</summary>
    public const long DefaultBytes = 5L * 1024 * 1024 * 1024;

    /// <summary>Gets the quota of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quota in bytes.</returns>
    public async Task<long> LimitAsync(CancellationToken cancellationToken)
    {
        var rows = await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return rows.Select(s => s.QuotaBytes).FirstOrDefault(q => q is not null) ?? DefaultBytes;
    }

    /// <summary>Gets the bytes the files of the company take in the vault.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The size in bytes.</returns>
    public async Task<long> UsedAsync(CancellationToken cancellationToken)
    {
        var sizes = await executor.ToListAsync(versions.Query().Where(v => v.BlobId != null).Select(v => v.SizeBytes), cancellationToken).ConfigureAwait(false);
        return sizes.Sum();
    }

    /// <summary>Gets the quota and what the company uses of it.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The usage.</returns>
    public async Task<DmsStorageUsageDto> UsageAsync(CancellationToken cancellationToken)
    {
        var rows = await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var custom = rows.Select(s => s.QuotaBytes).FirstOrDefault(q => q is not null);
        var limit = custom ?? DefaultBytes;
        var used = await UsedAsync(cancellationToken).ConfigureAwait(false);
        return new DmsStorageUsageDto
        {
            QuotaBytes = limit,
            UsedBytes = used,
            AvailableBytes = Math.Max(0, limit - used),
            UsedPercent = limit == 0 ? 100m : Math.Round(used * 100m / limit, 2, MidpointRounding.AwayFromZero),
            IsDefaultQuota = custom is null,
        };
    }

    /// <summary>Sets the quota of the company; the caller saves.</summary>
    /// <param name="quotaBytes">The quota in bytes; null goes back to the default.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task SetAsync(long? quotaBytes, CancellationToken cancellationToken)
    {
        var rows = await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        if (rows.Count == 0)
        {
            await settings.AddAsync(new DmsStorageSetting { QuotaBytes = quotaBytes }, cancellationToken).ConfigureAwait(false);
            return;
        }

        foreach (var row in rows)
        {
            row.QuotaBytes = quotaBytes;
            settings.Update(row);
        }
    }

    /// <summary>Requires room for more bytes.</summary>
    /// <param name="bytes">The size of the new file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The quota would be exceeded.</exception>
    public async Task EnsureRoomAsync(long bytes, CancellationToken cancellationToken)
    {
        var limit = await LimitAsync(cancellationToken).ConfigureAwait(false);
        var used = await UsedAsync(cancellationToken).ConfigureAwait(false);
        if (used + bytes > limit)
        {
            throw DmsDocumentErrors.QuotaExceeded();
        }
    }
}
