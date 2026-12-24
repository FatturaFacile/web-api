// <copyright file="DetermineTaxTreatmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Handles <see cref="DetermineTaxTreatmentCommand"/>.</summary>
/// <param name="service">The determination.</param>
public sealed class DetermineTaxTreatmentCommandHandler(TaxDeterminationService service) : IRequestHandler<DetermineTaxTreatmentCommand, TaxDeterminationDto>
{
    /// <inheritdoc/>
    public Task<TaxDeterminationDto> Handle(DetermineTaxTreatmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return service.DetermineAsync(request.ToInput(), cancellationToken);
    }
}
