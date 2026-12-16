// <copyright file="GetDossierPdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Notices;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>Handles <see cref="GetDossierPdfQuery"/>.</summary>
/// <param name="reader">The dossier reader.</param>
/// <param name="files">The dossier files.</param>
public sealed class GetDossierPdfQueryHandler(DunningDossierReader reader, DossierFiles files) : IRequestHandler<GetDossierPdfQuery, NoticeFileDto>
{
    /// <inheritdoc/>
    public Task<NoticeFileDto> Handle(GetDossierPdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NoticeFileDto> HandleCoreAsync(GetDossierPdfQuery request, CancellationToken cancellationToken)
    {
        var dossier = await reader.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await files.PdfAsync(dossier, cancellationToken).ConfigureAwait(false);
    }
}
