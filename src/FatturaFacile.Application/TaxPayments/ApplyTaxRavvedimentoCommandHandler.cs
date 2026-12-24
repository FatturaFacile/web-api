// <copyright file="ApplyTaxRavvedimentoCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="ApplyTaxRavvedimentoCommand"/>.</summary>
/// <param name="service">The ravvedimento.</param>
/// <param name="store">The delegations.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApplyTaxRavvedimentoCommandHandler(TaxRavvedimentoService service, TaxF24Store store, IUnitOfWork unitOfWork)
    : IRequestHandler<ApplyTaxRavvedimentoCommand, TaxF24Dto>
{
    /// <inheritdoc/>
    public Task<TaxF24Dto> Handle(ApplyTaxRavvedimentoCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaxF24Dto> HandleCoreAsync(ApplyTaxRavvedimentoCommand request, CancellationToken cancellationToken)
    {
        var (f24, lines) = await service.ApplyAsync(request.Id, request.Input, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(f24, lines);
    }
}
