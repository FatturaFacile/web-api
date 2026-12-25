// <copyright file="GetGeoPriceListQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Handles <see cref="GetGeoPriceListQuery"/>.</summary>
/// <param name="views">The price list views.</param>
public sealed class GetGeoPriceListQueryHandler(GeoPriceListViews views) : IRequestHandler<GetGeoPriceListQuery, GeoPriceListDto>
{
    /// <inheritdoc/>
    public Task<GeoPriceListDto> Handle(GetGeoPriceListQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GeoPriceListDto> HandleCoreAsync(GetGeoPriceListQuery request, CancellationToken cancellationToken)
    {
        var list = await views.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await views.ViewAsync(list, cancellationToken).ConfigureAwait(false);
    }
}
