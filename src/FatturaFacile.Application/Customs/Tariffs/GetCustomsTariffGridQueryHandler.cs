// <copyright file="GetCustomsTariffGridQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Customs.Tariffs;

/// <summary>Handles <see cref="GetCustomsTariffGridQuery"/>.</summary>
/// <param name="store">The grids.</param>
public sealed class GetCustomsTariffGridQueryHandler(CustomsTariffStore store) : IRequestHandler<GetCustomsTariffGridQuery, CustomsTariffGridDto>
{
    /// <inheritdoc/>
    public Task<CustomsTariffGridDto> Handle(GetCustomsTariffGridQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsTariffGridDto> HandleCoreAsync(GetCustomsTariffGridQuery request, CancellationToken cancellationToken)
    {
        var grid = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var rates = await store.RatesAsync(grid.Id, cancellationToken).ConfigureAwait(false);
        return store.Present(grid) with { Rates = [.. rates.Select(store.Present)] };
    }
}
