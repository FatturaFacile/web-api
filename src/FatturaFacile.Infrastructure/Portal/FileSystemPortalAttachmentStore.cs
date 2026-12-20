// <copyright file="FileSystemPortalAttachmentStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.Portal;

/// <summary>
/// Reads customer portal attachments from a configured directory on the local file system.
/// </summary>
/// <param name="options">The storage options.</param>
public sealed class FileSystemPortalAttachmentStore(IOptions<PortalAttachmentStorageOptions> options) : IPortalAttachmentStore
{
    /// <inheritdoc/>
    public Task<byte[]?> ReadAsync(string storagePath, CancellationToken cancellationToken)
    {
        var full = Resolve(storagePath);
        return ReadCoreAsync(full, cancellationToken);
    }

    private static async Task<byte[]?> ReadCoreAsync(string fullPath, CancellationToken cancellationToken) =>
        File.Exists(fullPath)
            ? await File.ReadAllBytesAsync(fullPath, cancellationToken).ConfigureAwait(false)
            : null;

    private string Resolve(string storagePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(storagePath);
        var configured = options.Value.Directory;
        var root = Path.GetFullPath(string.IsNullOrWhiteSpace(configured)
            ? Path.Combine(AppContext.BaseDirectory, "App_Data", "portal-attachments")
            : configured);

        var full = Path.GetFullPath(Path.Combine(root, storagePath));
        return full.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.Ordinal)
            ? full
            : throw new InvalidOperationException("The attachment path leaves the storage directory.");
    }
}
