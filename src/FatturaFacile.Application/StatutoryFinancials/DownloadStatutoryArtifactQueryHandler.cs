// <copyright file="DownloadStatutoryArtifactQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Handles <see cref="DownloadStatutoryArtifactQuery"/>; a file that no longer matches its hash is not served.</summary>
/// <param name="access">The lookups of dossiers.</param>
/// <param name="deposits">The deposit packages.</param>
public sealed class DownloadStatutoryArtifactQueryHandler(DossierAccess access, DepositPackages deposits)
    : IRequestHandler<DownloadStatutoryArtifactQuery, ArtifactContentDto>
{
    /// <inheritdoc/>
    public Task<ArtifactContentDto> Handle(DownloadStatutoryArtifactQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ArtifactContentDto> HandleCoreAsync(DownloadStatutoryArtifactQuery request, CancellationToken cancellationToken)
    {
        var dossier = await access.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var artifact = await deposits.ArtifactAsync(dossier.Id, request.ArtifactId, cancellationToken).ConfigureAwait(false);
        var content = await deposits.ContentAsync(artifact, cancellationToken).ConfigureAwait(false);
        return string.Equals(ArtifactVerifier.Hash(content), artifact.Sha256, StringComparison.Ordinal)
            ? new ArtifactContentDto(content, artifact.MimeType, artifact.FileName)
            : throw StatutoryErrors.ArtifactAltered();
    }
}
