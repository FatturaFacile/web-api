// <copyright file="GetDossierBundleQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Notices;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>Handles <see cref="GetDossierBundleQuery"/>.</summary>
/// <param name="reader">The dossier reader.</param>
/// <param name="files">The dossier files.</param>
public sealed class GetDossierBundleQueryHandler(DunningDossierReader reader, DossierFiles files) : IRequestHandler<GetDossierBundleQuery, NoticeFileDto>
{
    /// <inheritdoc/>
    public Task<NoticeFileDto> Handle(GetDossierBundleQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NoticeFileDto> HandleCoreAsync(GetDossierBundleQuery request, CancellationToken cancellationToken)
    {
        var dossier = await reader.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await files.BundleAsync(dossier, cancellationToken).ConfigureAwait(false);
    }
}
