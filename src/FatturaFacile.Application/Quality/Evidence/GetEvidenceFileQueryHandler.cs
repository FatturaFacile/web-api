// <copyright file="GetEvidenceFileQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using MediatR;

namespace FatturaFacile.Application.Quality.Evidence;

/// <summary>Handles <see cref="GetEvidenceFileQuery"/>.</summary>
/// <param name="vault">The evidence.</param>
/// <param name="store">The files.</param>
public sealed class GetEvidenceFileQueryHandler(EvidenceVault vault, IQualityEvidenceStore store) : IRequestHandler<GetEvidenceFileQuery, EvidenceDownload>
{
    /// <inheritdoc/>
    public Task<EvidenceDownload> Handle(GetEvidenceFileQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EvidenceDownload> HandleCoreAsync(GetEvidenceFileQuery request, CancellationToken cancellationToken)
    {

        var evidence = await vault.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var content = await store.ReadAsync(evidence.Path, cancellationToken).ConfigureAwait(false) ?? throw QualityErrors.EvidenceNotFound();
        return new EvidenceDownload(evidence.OriginalName, evidence.MimeType, content);
    }
}
