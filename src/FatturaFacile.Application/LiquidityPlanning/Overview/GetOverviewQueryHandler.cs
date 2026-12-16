// <copyright file="GetOverviewQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Forecast;
using MediatR;

namespace FatturaFacile.Application.LiquidityPlanning.Overview;

/// <summary>Handles <see cref="GetOverviewQuery"/>.</summary>
/// <param name="resolver">The scenario resolver.</param>
/// <param name="forecast">The forecast.</param>
public sealed class GetOverviewQueryHandler(OverviewResolver resolver, ForecastService forecast) : IRequestHandler<GetOverviewQuery, OverviewDto>
{
    /// <inheritdoc/>
    public Task<OverviewDto> Handle(GetOverviewQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OverviewDto> HandleCoreAsync(GetOverviewQuery request, CancellationToken cancellationToken)
    {
        var (levers, info) = await resolver.ResolveAsync(request, cancellationToken).ConfigureAwait(false);
        return await forecast.OverviewAsync(levers, request.AsOf.Value, info, cancellationToken).ConfigureAwait(false);
    }
}
