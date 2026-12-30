// <copyright file="SimulateTaxRavvedimentoQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="SimulateTaxRavvedimentoQuery"/>.</summary>
/// <param name="service">The ravvedimento.</param>
public sealed class SimulateTaxRavvedimentoQueryHandler(TaxRavvedimentoService service)
    : IRequestHandler<SimulateTaxRavvedimentoQuery, TaxRavvedimentoSimulationDto>
{
    /// <inheritdoc/>
    public Task<TaxRavvedimentoSimulationDto> Handle(SimulateTaxRavvedimentoQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return service.SimulateAsync(request.Input, cancellationToken);
    }
}
