// <copyright file="GetOssReturnXmlQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxEngine;
using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Handles <see cref="GetOssReturnXmlQuery"/>.</summary>
/// <param name="store">The returns.</param>
/// <param name="files">The files.</param>
public sealed class GetOssReturnXmlQueryHandler(OssReturnStore store, IRepository<TaxEngineOssXmlFile> files)
    : IRequestHandler<GetOssReturnXmlQuery, OssXmlDownload>
{
    /// <inheritdoc/>
    public Task<OssXmlDownload> Handle(GetOssReturnXmlQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OssXmlDownload> HandleCoreAsync(GetOssReturnXmlQuery request, CancellationToken cancellationToken)
    {
        var row = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var file = row.ExportedXmlFileId is { } id ? await files.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return file is { IsDeleted: false } ? new OssXmlDownload(file.FileName, file.Sha256Checksum, file.XmlPayload) : throw TaxEngineErrors.XmlNotExported();
    }
}
