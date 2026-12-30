// <copyright file="IOaiAttachmentDownloader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Fetches a signed download address. The caller checks the address first.</summary>
public interface IOaiAttachmentDownloader
{
    /// <summary>Downloads a file without credentials and without following redirects.</summary>
    /// <param name="address">The address.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The HTTP status (0 when not reached) and the content of a successful answer within the size limit.</returns>
    public Task<(int Status, ReadOnlyMemory<byte>? Content)> DownloadAsync(Uri address, CancellationToken cancellationToken);
}
