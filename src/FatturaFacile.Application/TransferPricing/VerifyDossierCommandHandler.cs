// <copyright file="VerifyDossierCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="VerifyDossierCommand"/>.</summary>
/// <param name="store">The store.</param>
/// <param name="currentUser">The user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class VerifyDossierCommandHandler(DossierStore store, ICurrentUserService currentUser, IUnitOfWork unitOfWork)
    : IRequestHandler<VerifyDossierCommand, DossierDto>
{
    /// <inheritdoc/>
    public Task<DossierDto> Handle(VerifyDossierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DossierDto> HandleCoreAsync(VerifyDossierCommand request, CancellationToken cancellationToken)
    {
        var dossier = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        store.Verify(dossier, currentUser.UserId, request.Note);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await store.ViewAsync(dossier, cancellationToken).ConfigureAwait(false);
    }
}
