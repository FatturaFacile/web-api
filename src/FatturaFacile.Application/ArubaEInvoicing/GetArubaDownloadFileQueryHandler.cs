// <copyright file="GetArubaDownloadFileQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Handles <see cref="GetArubaDownloadFileQuery"/>: a request whose archive is not stored has no file.</summary>
/// <param name="downloads">The download requests.</param>
/// <param name="storage">The file storage.</param>
public sealed class GetArubaDownloadFileQueryHandler(IRepository<ArubaDownload> downloads, ArubaFileStorage storage)
    : IRequestHandler<GetArubaDownloadFileQuery, ArubaFileDto>
{
    /// <inheritdoc/>
    public Task<ArubaFileDto> Handle(GetArubaDownloadFileQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ArubaFileDto> HandleCoreAsync(GetArubaDownloadFileQuery request, CancellationToken cancellationToken)
    {
        var download = await downloads.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ArubaErrors.DownloadNotFound();
        var content = download.StoragePath is { } path ? await storage.ReadAsync(path, cancellationToken).ConfigureAwait(false) : null;
        return content is null
            ? throw ArubaErrors.FileNotFound()
            : new ArubaFileDto(content, $"aruba-{download.Direction}-{download.Id:N}.zip", "application/zip");
    }
}
