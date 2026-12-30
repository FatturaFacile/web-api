// <copyright file="FileSystemOaiAttachmentStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.OpenApiInvoice;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.OpenApiInvoice;

/// <summary>Keeps the attachments in a directory of the file system.</summary>
/// <param name="options">The options.</param>
public sealed class FileSystemOaiAttachmentStore(IOptions<OpenApiInvoiceOptions> options) : IOaiAttachmentStore
{
    /// <inheritdoc/>
    public Task SaveAsync(string path, ReadOnlyMemory<byte> content, CancellationToken cancellationToken)
    {
        var full = Resolve(path);
        _ = Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        return File.WriteAllBytesAsync(full, content.ToArray(), cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<ReadOnlyMemory<byte>?> ReadAsync(string path, CancellationToken cancellationToken)
    {
        var full = Resolve(path);
        return File.Exists(full) ? await File.ReadAllBytesAsync(full, cancellationToken).ConfigureAwait(false) : (ReadOnlyMemory<byte>?)null;
    }

    private string Resolve(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var configured = options.Value.AttachmentDirectory;
        var root = Path.GetFullPath(string.IsNullOrWhiteSpace(configured) ? Path.Combine(AppContext.BaseDirectory, "App_Data", "openapi-invoice") : configured);
        var full = Path.GetFullPath(Path.Combine(root, path));
        return full.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.Ordinal)
            ? full
            : throw new InvalidOperationException("The file path leaves the storage directory.");
    }
}
