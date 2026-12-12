// <copyright file="DownloadF24QuietanzaQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Common;
using MediatR;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Reads the stored receipt.</summary>
/// <param name="store">The delegation reader.</param>
/// <param name="files">The file store.</param>
public sealed class DownloadF24QuietanzaQueryHandler(F24DelegationStore store, ITreasuryFileStore files) : IRequestHandler<DownloadF24QuietanzaQuery, F24FileDto>
{
    /// <inheritdoc/>
    public Task<F24FileDto> Handle(DownloadF24QuietanzaQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<F24FileDto> HandleCoreAsync(DownloadF24QuietanzaQuery request, CancellationToken cancellationToken)
    {
        var delegation = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var content = delegation.QuietanzaFilePath is { } path ? await files.ReadAsync(path, cancellationToken).ConfigureAwait(false) : null;
        return content is null ? throw F24Errors.NoReceipt() : new F24FileDto(content, delegation.QuietanzaFileName!, Hash: null);
    }
}
