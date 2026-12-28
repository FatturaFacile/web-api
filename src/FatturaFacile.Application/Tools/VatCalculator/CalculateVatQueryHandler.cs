// <copyright file="CalculateVatQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Tools.VatCalculator;

/// <summary>Handles <see cref="CalculateVatQuery"/>.</summary>
public sealed class CalculateVatQueryHandler : IRequestHandler<CalculateVatQuery, VatCalculationDto>
{
    /// <inheritdoc/>
    public Task<VatCalculationDto> Handle(CalculateVatQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(VatCalculation.Calculate(request.Input));
    }
}
