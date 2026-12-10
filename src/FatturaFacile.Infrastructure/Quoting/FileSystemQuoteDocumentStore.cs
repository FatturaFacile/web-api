// <copyright file="FileSystemQuoteDocumentStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Application.Quoting.Documents;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.Quoting;

/// <summary>
/// Stores the signed proposals and the audit certificates of the quotes in a directory of the file system; a path that leaves
/// the directory is refused.
/// </summary>
/// <param name="options">The quoting settings.</param>
public sealed class FileSystemQuoteDocumentStore(IOptions<QuotingOptions> options) : IQuoteDocumentStore
{
    /// <inheritdoc/>
    public Task SaveAsync(string path, byte[] content, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(content);
        var full = Resolve(path);
        _ = Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        return File.WriteAllBytesAsync(full, content, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<byte[]?> ReadAsync(string path, CancellationToken cancellationToken)
    {
        var full = Resolve(path);
        return File.Exists(full) ? await File.ReadAllBytesAsync(full, cancellationToken).ConfigureAwait(false) : null;
    }

    private string Resolve(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var configured = options.Value.StorageDirectory;
        var root = Path.GetFullPath(string.IsNullOrWhiteSpace(configured) ? Path.Combine(AppContext.BaseDirectory, "App_Data", "quotes") : configured);
        var full = Path.GetFullPath(Path.Combine(root, path));
        return full.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.Ordinal)
            ? full
            : throw new InvalidOperationException("The file path leaves the storage directory.");
    }
}
