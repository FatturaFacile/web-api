// <copyright file="StoreTaxRavvedimentoCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="StoreTaxRavvedimentoCommand"/>.</summary>
/// <param name="service">The ravvedimento.</param>
/// <param name="store">The delegations.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class StoreTaxRavvedimentoCommandHandler(TaxRavvedimentoService service, TaxF24Store store, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<StoreTaxRavvedimentoCommand, TaxRavvedimentoCalculationDto>
{
    /// <inheritdoc/>
    public Task<TaxRavvedimentoCalculationDto> Handle(StoreTaxRavvedimentoCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaxRavvedimentoCalculationDto> HandleCoreAsync(StoreTaxRavvedimentoCommand request, CancellationToken cancellationToken)
    {
        if (request.Input.F24Id is { } id)
        {
            _ = await store.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        }

        var calculation = await service.StoreAsync(request.Input, request.Input.F24Id, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<TaxRavvedimentoCalculationDto>(calculation);
    }
}
