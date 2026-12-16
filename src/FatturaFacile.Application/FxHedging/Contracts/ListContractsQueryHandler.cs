// <copyright file="ListContractsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Contracts;

/// <summary>Handles <see cref="ListContractsQuery"/>.</summary>
/// <param name="contracts">The contracts.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListContractsQueryHandler(IRepository<FxDerivativeContract> contracts, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListContractsQuery, GridResult<ContractDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ContractDto>> Handle(ListContractsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<FxDerivativeContract> Filter(IQueryable<FxDerivativeContract> query, ContractFilters filters)
    {
        if (!string.IsNullOrWhiteSpace(filters.Status))
        {
            var status = filters.Status.Trim();
            query = query.Where(c => c.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(filters.InstrumentType))
        {
            var instrument = filters.InstrumentType.Trim();
            query = query.Where(c => c.InstrumentType == instrument);
        }

        if (!string.IsNullOrWhiteSpace(filters.HedgePurpose))
        {
            var purpose = filters.HedgePurpose.Trim();
            query = query.Where(c => c.HedgePurpose == purpose);
        }

        if (!string.IsNullOrWhiteSpace(filters.BuyCurrency))
        {
            var buy = filters.BuyCurrency.Trim().ToUpperInvariant();
            query = query.Where(c => c.BuyCurrency == buy);
        }

        if (!string.IsNullOrWhiteSpace(filters.SellCurrency))
        {
            var sell = filters.SellCurrency.Trim().ToUpperInvariant();
            query = query.Where(c => c.SellCurrency == sell);
        }

        if (DateOnly.TryParse(filters.MaturityFrom, CultureInfo.InvariantCulture, out var from))
        {
            query = query.Where(c => c.MaturityDate >= from);
        }

        return DateOnly.TryParse(filters.MaturityTo, CultureInfo.InvariantCulture, out var to) ? query.Where(c => c.MaturityDate <= to) : query;
    }

    private async Task<GridResult<ContractDto>> HandleCoreAsync(ListContractsQuery request, CancellationToken cancellationToken)
    {
        var source = Filter(contracts.Query(), request.Filters).OrderByDescending(c => c.MaturityDate).ThenBy(c => c.ContractCode);
        var result = await gridQuery.ExecuteAsync(source, ContractGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<ContractDto>(values);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<ContractDto>([.. page.Items.Select(mapper.Map<ContractDto>)], page.Total, page.CurrentPage, page.PerPage));
    }
}
