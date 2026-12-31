// <copyright file="GenerateRunDossierCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="GenerateRunDossierCommand"/>.</summary>
/// <param name="writer">The runs.</param>
/// <param name="store">The store.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GenerateRunDossierCommandHandler(RunWriter writer, DossierStore store, IUnitOfWork unitOfWork)
    : IRequestHandler<GenerateRunDossierCommand, DossierDto>
{
    /// <inheritdoc/>
    public Task<DossierDto> Handle(GenerateRunDossierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DossierDto> HandleCoreAsync(GenerateRunDossierCommand request, CancellationToken cancellationToken)
    {
        var run = await writer.RequireAsync(request.RunId, cancellationToken).ConfigureAwait(false);
        var dossier = await store.ReplaceForRunAsync(run, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await store.ViewAsync(dossier, cancellationToken).ConfigureAwait(false);
    }
}
