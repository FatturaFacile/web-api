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
