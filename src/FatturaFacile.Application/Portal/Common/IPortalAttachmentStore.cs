// <copyright file="IPortalAttachmentStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Portal.Common;

/// <summary>
/// Reads stored attachment bytes for customer portal downloads.
/// </summary>
public interface IPortalAttachmentStore
{
    /// <summary>Reads the attachment content from storage, or returns <see langword="null"/> when missing.</summary>
    /// <param name="storagePath">The relative storage path.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file bytes, or <see langword="null"/> when not found.</returns>
    public Task<byte[]?> ReadAsync(string storagePath, CancellationToken cancellationToken);

    /// <summary>Saves attachment content to storage at the specified relative path.</summary>
    /// <param name="storagePath">The relative storage path.</param>
    /// <param name="content">The file bytes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task representing the asynchronous write operation.</returns>
    public Task SaveAsync(string storagePath, ReadOnlyMemory<byte> content, CancellationToken cancellationToken);
}
