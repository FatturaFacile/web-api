// <copyright file="VerifyStatutoryArtifactCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.StatutoryFinancials;
using MediatR;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Handles <see cref="VerifyStatutoryArtifactCommand"/>.</summary>
/// <param name="artifacts">The documents.</param>
/// <param name="access">The lookups of dossiers.</param>
/// <param name="deposits">The deposit packages.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class VerifyStatutoryArtifactCommandHandler(
    IRepository<StatutoryArtifact> artifacts,
    DossierAccess access,
    DepositPackages deposits,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<VerifyStatutoryArtifactCommand, StatutoryArtifactDto>
{
    /// <inheritdoc/>
    public Task<StatutoryArtifactDto> Handle(VerifyStatutoryArtifactCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StatutoryArtifactDto> HandleCoreAsync(VerifyStatutoryArtifactCommand request, CancellationToken cancellationToken)
    {
        var dossier = await access.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var artifact = await deposits.ArtifactAsync(dossier.Id, request.ArtifactId, cancellationToken).ConfigureAwait(false);
        var content = await deposits.ContentAsync(artifact, cancellationToken).ConfigureAwait(false);
        artifact.VerificationJson = StatutoryJson.Write(ArtifactVerifier.Verify(content, artifact.MimeType, artifact.Sha256, artifact.SizeBytes));
        artifacts.Update(artifact);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<StatutoryArtifactDto>(artifact);
    }
}
