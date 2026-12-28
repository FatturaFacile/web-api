// <copyright file="CalculateMarginQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Tools.PriceMargin;

/// <summary>Handles <see cref="CalculateMarginQuery"/>.</summary>
public sealed class CalculateMarginQueryHandler : IRequestHandler<CalculateMarginQuery, MarginResultDto>
{
    /// <inheritdoc/>
    public Task<MarginResultDto> Handle(CalculateMarginQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(MarginCalculation.Calculate(request.Input));
    }
}
