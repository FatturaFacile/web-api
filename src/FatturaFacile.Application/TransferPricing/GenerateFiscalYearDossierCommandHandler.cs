// <copyright file="GenerateFiscalYearDossierCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="GenerateFiscalYearDossierCommand"/>.</summary>
/// <param name="store">The store.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GenerateFiscalYearDossierCommandHandler(DossierStore store, IUnitOfWork unitOfWork)
    : IRequestHandler<GenerateFiscalYearDossierCommand, DossierDto>
{
    /// <inheritdoc/>
    public Task<DossierDto> Handle(GenerateFiscalYearDossierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DossierDto> HandleCoreAsync(GenerateFiscalYearDossierCommand request, CancellationToken cancellationToken)
    {
        var dossier = await store.ForFiscalYearAsync(request.FiscalYear, persist: true, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await store.ViewAsync(dossier, cancellationToken).ConfigureAwait(false);
    }
}
