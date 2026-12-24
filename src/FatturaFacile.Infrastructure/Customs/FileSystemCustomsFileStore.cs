// <copyright file="FileSystemCustomsFileStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Customs.Dossiers;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.Customs;

/// <summary>Keeps the files of the customs module in a directory of the file system.</summary>
/// <param name="options">The storage options.</param>
public sealed class FileSystemCustomsFileStore(IOptions<CustomsStorageOptions> options) : ICustomsFileStore
{
    /// <inheritdoc/>
    public Task SaveAsync(string path, ReadOnlyMemory<byte> content, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var configured = options.Value.Directory;
        var root = Path.GetFullPath(string.IsNullOrWhiteSpace(configured) ? Path.Combine(AppContext.BaseDirectory, "App_Data", "customs") : configured);
        var full = Path.GetFullPath(Path.Combine(root, path));
        if (!full.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("The file path leaves the storage directory.");
        }

        _ = Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        return File.WriteAllBytesAsync(full, content.ToArray(), cancellationToken);
    }
}
