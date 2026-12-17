// <copyright file="GetSpcChartQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>Handles <see cref="GetSpcChartQuery"/>.</summary>
/// <param name="characteristics">The characteristic book.</param>
/// <param name="samples">The sample book.</param>
public sealed class GetSpcChartQueryHandler(SpcCharacteristicBook characteristics, SpcSampleBook samples) : IRequestHandler<GetSpcChartQuery, SpcChartDto>
{
    /// <inheritdoc/>
    public Task<SpcChartDto> Handle(GetSpcChartQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SpcChartDto> HandleCoreAsync(GetSpcChartQuery request, CancellationToken cancellationToken)
    {
        var characteristic = await characteristics.RequireAsync(request.CharacteristicId, cancellationToken).ConfigureAwait(false);
        return await samples.ChartAsync(characteristic, Math.Clamp(request.Limit ?? 100, 2, 500), cancellationToken).ConfigureAwait(false);
    }
}
