// <copyright file="ListIntercompanyPeriodRatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="ListIntercompanyPeriodRatesQuery"/>.
/// </summary>
/// <param name="scope">The group access.</param>
/// <param name="rates">The period rates.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListIntercompanyPeriodRatesQueryHandler(
    IntercompanyGroupScope scope,
    IRepository<IntercompanyPeriodRate> rates,
    IMapper mapper)
    : IRequestHandler<ListIntercompanyPeriodRatesQuery, IReadOnlyList<IntercompanyPeriodRateDto>>
{
    /// <inheritdoc />
    public Task<IReadOnlyList<IntercompanyPeriodRateDto>> Handle(ListIntercompanyPeriodRatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<IntercompanyPeriodRateDto>> HandleCoreAsync(ListIntercompanyPeriodRatesQuery request, CancellationToken cancellationToken)
    {
        var group = await scope.GetAsync(request.GroupId, cancellationToken).ConfigureAwait(false);
        var rows = await rates.ListAsync(r => r.GroupCurrency == group.GroupCurrency, cancellationToken).ConfigureAwait(false);
        var currency = request.Currency?.ToUpperInvariant();
        var selected = rows.AsEnumerable();
        if (currency is not null)
        {
            selected = selected.Where(r => string.Equals(r.Currency, currency, StringComparison.Ordinal));
        }

        if (request.RateType is { } type)
        {
            selected = selected.Where(r => string.Equals(r.RateType, type, StringComparison.Ordinal));
        }

        if (request.PeriodEnd is { } end)
        {
            selected = selected.Where(r => r.PeriodEnd == end);
        }

        var ordered = selected
            .OrderByDescending(r => r.PeriodEnd)
            .ThenBy(r => r.Currency, StringComparer.Ordinal)
            .ThenBy(r => r.RateType, StringComparer.Ordinal);
        return [.. ordered.Select(mapper.Map<IntercompanyPeriodRateDto>)];
    }
}
