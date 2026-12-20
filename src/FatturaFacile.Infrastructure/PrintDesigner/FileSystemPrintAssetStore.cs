// <copyright file="FileSystemPrintAssetStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PrintDesigner;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.PrintDesigner;

/// <summary>
/// Reads the pictures of the letterhead from a directory of the file system, one sub-directory per company. A path that leaves the directory of the
/// company, a missing file and a file over the size limit are not pictures: they are not read.
/// </summary>
/// <param name="options">The storage options.</param>
public sealed class FileSystemPrintAssetStore(IOptions<PrintAssetStorageOptions> options) : IPrintAssetStore
{
    /// <inheritdoc/>
    public Task<byte[]?> ReadAsync(Guid tenantId, string path, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(path);
        return ReadCoreAsync(tenantId, path, cancellationToken);
    }

    private async Task<byte[]?> ReadCoreAsync(Guid tenantId, string path, CancellationToken cancellationToken)
    {
        var configured = options.Value.Directory;
        var root = Path.GetFullPath(string.IsNullOrWhiteSpace(configured) ? Path.Combine(AppContext.BaseDirectory, "App_Data", "print-assets") : configured);
        var home = Path.Combine(root, tenantId.ToString("D"));
        var full = Path.GetFullPath(Path.Combine(home, path));
        var readable = full.StartsWith(home + Path.DirectorySeparatorChar, StringComparison.Ordinal) && File.Exists(full) && new FileInfo(full).Length <= options.Value.MaxBytes;
        return readable ? await File.ReadAllBytesAsync(full, cancellationToken).ConfigureAwait(false) : null;
    }
}
