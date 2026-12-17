// <copyright file="AttachNonconformityEvidenceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Evidence;

/// <summary>Handles <see cref="AttachNonconformityEvidenceCommand"/>.</summary>
/// <param name="book">The non-conformities.</param>
/// <param name="vault">The evidence.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AttachNonconformityEvidenceCommandHandler(NonconformityBook book, EvidenceVault vault, IUnitOfWork unitOfWork) : IRequestHandler<AttachNonconformityEvidenceCommand, EvidenceDto>
{
    /// <inheritdoc/>
    public Task<EvidenceDto> Handle(AttachNonconformityEvidenceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EvidenceDto> HandleCoreAsync(AttachNonconformityEvidenceCommand request, CancellationToken cancellationToken)
    {

        var record = await book.RequireOpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var evidence = await vault.AttachAsync(request.File!, request.Caption, record, actionId: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return vault.Describe(evidence);
    }
}
