// <copyright file="UpdateEvidenceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Evidence;

/// <summary>Handles <see cref="UpdateEvidenceCommand"/>.</summary>
/// <param name="vault">The evidence.</param>
/// <param name="records">The evidence repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateEvidenceCommandHandler(EvidenceVault vault, IRepository<QualityEvidence> records, IUnitOfWork unitOfWork) : IRequestHandler<UpdateEvidenceCommand, EvidenceDto>
{
    /// <inheritdoc/>
    public Task<EvidenceDto> Handle(UpdateEvidenceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EvidenceDto> HandleCoreAsync(UpdateEvidenceCommand request, CancellationToken cancellationToken)
    {

        var evidence = await vault.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        evidence.Caption = request.Caption.Value;
        records.Update(evidence);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return vault.Describe(evidence);
    }
}
