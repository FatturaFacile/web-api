// <copyright file="ArubaFileStorage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Keeps the files of the active company in the file store of the module, in a folder of the company.</summary>
/// <param name="store">The file store.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class ArubaFileStorage(IArubaFileStore store, ITenantProvider tenants)
{
    /// <summary>Saves a file.</summary>
    /// <param name="folder">The kind of file; it names a sub-folder.</param>
    /// <param name="name">The file name.</param>
    /// <param name="content">The content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The relative path to store on the row.</returns>
    public async Task<string> SaveAsync(string folder, string name, ReadOnlyMemory<byte> content, CancellationToken cancellationToken)
    {
        var tenant = tenants.TenantId ?? Guid.Empty;
        var path = $"{tenant:N}/{folder}/{name}";
        await store.SaveAsync(path, content, cancellationToken).ConfigureAwait(false);
        return path;
    }

    /// <summary>Reads a stored file.</summary>
    /// <param name="path">The relative path kept on the row.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The content, or <see langword="null"/> when the file is gone.</returns>
    public Task<byte[]?> ReadAsync(string path, CancellationToken cancellationToken) => store.ReadAsync(path, cancellationToken);
}
