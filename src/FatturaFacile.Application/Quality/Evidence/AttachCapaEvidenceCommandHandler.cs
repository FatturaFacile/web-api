// <copyright file="AttachCapaEvidenceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Capa;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Evidence;

/// <summary>Handles <see cref="AttachCapaEvidenceCommand"/>.</summary>
/// <param name="book">The actions.</param>
/// <param name="vault">The evidence.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AttachCapaEvidenceCommandHandler(CapaBook book, EvidenceVault vault, IUnitOfWork unitOfWork) : IRequestHandler<AttachCapaEvidenceCommand, EvidenceDto>
{
    /// <inheritdoc/>
    public Task<EvidenceDto> Handle(AttachCapaEvidenceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EvidenceDto> HandleCoreAsync(AttachCapaEvidenceCommand request, CancellationToken cancellationToken)
    {

        var action = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var record = await book.RecordOfAsync(action, cancellationToken).ConfigureAwait(false);
        var evidence = await vault.AttachAsync(request.File!, request.Caption, record, action.Id, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return vault.Describe(evidence);
    }
}
