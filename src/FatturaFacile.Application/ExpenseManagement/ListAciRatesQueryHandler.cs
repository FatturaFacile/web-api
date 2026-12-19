// <copyright file="ListAciRatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="ListAciRatesQuery"/>.</summary>
/// <param name="rates">The vehicle rates.</param>
/// <param name="actors">The actors.</param>
/// <param name="queries">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListAciRatesQueryHandler(IRepository<ExpenseAciVehicleRate> rates, ExpenseActors actors, IQueryExecutor queries, IMapper mapper)
    : IRequestHandler<ListAciRatesQuery, IReadOnlyList<ExpenseAciRateDto>>
{
    private const int MaxRows = 500;

    /// <inheritdoc/>
    public Task<IReadOnlyList<ExpenseAciRateDto>> Handle(ListAciRatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ExpenseAciRateDto>> HandleCoreAsync(ListAciRatesQuery request, CancellationToken cancellationToken)
    {
        await actors.EnsureMemberAsync(cancellationToken).ConfigureAwait(false);
        var query = rates.Query();
        if (!string.IsNullOrEmpty(request.Source))
        {
            var source = request.Source;
            query = query.Where(x => x.Source == source);
        }

        if (!string.IsNullOrEmpty(request.VehicleCode))
        {
            var code = request.VehicleCode;
            query = query.Where(x => x.VehicleCode == code);
        }

        if (!string.IsNullOrEmpty(request.Fuel))
        {
            var fuel = request.Fuel;
            query = query.Where(x => x.Fuel == fuel);
        }

        if (!string.IsNullOrEmpty(request.VehicleClass))
        {
            var vehicleClass = request.VehicleClass;
            query = query.Where(x => x.VehicleClass == vehicleClass);
        }

        if (request.Search?.Trim() is { Length: > 0 } search)
        {
            var needle = search.ToUpperInvariant();
            query = query.Where(x => x.MakeModel.ToUpperInvariant().Contains(needle) || x.VehicleCode.ToUpperInvariant().Contains(needle));
        }

        if (request.OnDate is { } day)
        {
            query = query.Where(x => x.ValidFrom <= day && (x.ValidTo == null || x.ValidTo >= day));
        }

        var ordered = query.OrderBy(x => x.MakeModel).ThenBy(x => x.AnnualKmBracket).ThenByDescending(x => x.ValidFrom).ThenBy(x => x.Id).Take(MaxRows);
        var rows = await queries.ToListAsync(ordered, cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(mapper.Map<ExpenseAciRateDto>)];
    }
}
