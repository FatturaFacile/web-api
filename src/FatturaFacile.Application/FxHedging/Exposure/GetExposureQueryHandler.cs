// <copyright file="GetExposureQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.FxHedging.Common;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Exposure;

/// <summary>Handles <see cref="GetExposureQuery"/>.</summary>
/// <param name="calculator">The exposure calculator.</param>
/// <param name="clock">The clock.</param>
public sealed class GetExposureQueryHandler(FxExposureCalculator calculator, IDateTimeProvider clock) : IRequestHandler<GetExposureQuery, ExposureDto>
{
    /// <inheritdoc/>
    public Task<ExposureDto> Handle(GetExposureQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var asOf = FxQueryValues.Day(request.AsOf) ?? DateOnly.FromDateTime(clock.UtcNow);
        return calculator.ComputeAsync(asOf, FxQueryValues.Horizon(request.HorizonMonths), request.Currencies, cancellationToken);
    }
}
