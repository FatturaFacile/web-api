// <copyright file="ListExchangeRatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="ListExchangeRatesQuery"/>.</summary>
/// <param name="rates">The rates.</param>
/// <param name="views">The views.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListExchangeRatesQueryHandler(IRepository<PerimeterExchangeRate> rates, PerimeterViews views, IMapper mapper)
    : IRequestHandler<ListExchangeRatesQuery, IReadOnlyList<ExchangeRateDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ExchangeRateDto>> Handle(ListExchangeRatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ExchangeRateDto>> HandleCoreAsync(ListExchangeRatesQuery request, CancellationToken cancellationToken)
    {
        var perimeter = await views.RequireAsync(request.PerimeterId, cancellationToken).ConfigureAwait(false);
        var rows = await rates.ListAsync(r => r.PerimeterId == perimeter.Id, cancellationToken).ConfigureAwait(false);
        return mapper.Map<IReadOnlyList<ExchangeRateDto>>(rows.OrderBy(r => r.Currency, StringComparer.Ordinal).ThenBy(r => r.RateType, StringComparer.Ordinal).ThenBy(r => r.NodeId));
    }
}
