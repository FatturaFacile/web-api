// <copyright file="FileSystemPrintAssetStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Domain.Exceptions;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.PrintDesigner;

/// <summary>
/// Reads, writes and lists the pictures of the letterhead in a directory of the file system, one sub-directory per company. A path that leaves the
/// directory of the company, a missing file and a file over the size limit are not pictures: they are not read.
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

    /// <inheritdoc/>
    public Task WriteAsync(Guid tenantId, string path, byte[] content, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(content);
        var full = Resolve(tenantId, path) ?? throw new BusinessRuleViolationException("logo_path_invalid", "The path of the picture is not valid.");
        _ = Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        return File.WriteAllBytesAsync(full, content, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> DeleteAsync(Guid tenantId, string path, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(path);
        var full = Resolve(tenantId, path);
        if (full is null || !File.Exists(full))
        {
            return Task.FromResult(false);
        }

        File.Delete(full);
        return Task.FromResult(true);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<PrintAssetInfo>> ListAsync(Guid tenantId, string folder, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(folder);
        var directory = Resolve(tenantId, folder);
        if (directory is null || !Directory.Exists(directory))
        {
            return Task.FromResult<IReadOnlyList<PrintAssetInfo>>([]);
        }

        var prefix = folder.Trim('/').Replace('\\', '/') + "/";
        IReadOnlyList<PrintAssetInfo> files =
        [
            .. new DirectoryInfo(directory).EnumerateFiles().Select(file => new PrintAssetInfo(prefix + file.Name, file.Length, new DateTimeOffset(file.LastWriteTimeUtc, TimeSpan.Zero))),
        ];
        return Task.FromResult(files);
    }

    private string Home(Guid tenantId)
    {
        var configured = options.Value.Directory;
        var root = Path.GetFullPath(string.IsNullOrWhiteSpace(configured) ? Path.Combine(AppContext.BaseDirectory, "App_Data", "print-assets") : configured);
        return Path.Combine(root, tenantId.ToString("D"));
    }

    /// <summary>Resolves a relative path inside the directory of a company.</summary>
    /// <param name="tenantId">The company.</param>
    /// <param name="path">The relative path.</param>
    /// <returns>The full path, or <see langword="null"/> when the path leaves the directory of the company.</returns>
    private string? Resolve(Guid tenantId, string path)
    {
        var home = Home(tenantId);
        var full = Path.GetFullPath(Path.Combine(home, path));
        return full.StartsWith(home + Path.DirectorySeparatorChar, StringComparison.Ordinal) ? full : null;
    }

    private async Task<byte[]?> ReadCoreAsync(Guid tenantId, string path, CancellationToken cancellationToken)
    {
        var full = Resolve(tenantId, path);
        var readable = full is not null && File.Exists(full) && new FileInfo(full).Length <= options.Value.MaxBytes;
        return readable ? await File.ReadAllBytesAsync(full!, cancellationToken).ConfigureAwait(false) : null;
    }
}
