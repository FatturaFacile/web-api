// <copyright file="ListAbcCalculationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>Handles <see cref="ListAbcCalculationsQuery"/>.</summary>
/// <param name="calculations">The calculations.</param>
/// <param name="gridQuery">The grid.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListAbcCalculationsQueryHandler(IRepository<AbcProductCostCalculation> calculations, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListAbcCalculationsQuery, GridResult<AbcCalculationDto>>
{
    private static readonly GridColumnMap<AbcProductCostCalculation> Columns = new GridColumnMap<AbcProductCostCalculation>()
        .Add("product_family", c => c.ProductFamily)
        .Add("lot_number", c => c.LotNumber)
        .Add("valuation_strategy", c => c.ValuationStrategy);

    /// <inheritdoc/>
    public Task<GridResult<AbcCalculationDto>> Handle(ListAbcCalculationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<AbcCalculationDto>> HandleCoreAsync(ListAbcCalculationsQuery request, CancellationToken cancellationToken)
    {
        var selection = calculations.Query();
        if (!string.IsNullOrEmpty(request.ProductFamily))
        {
            selection = selection.Where(c => c.ProductFamily == request.ProductFamily);
        }

        if (request.Eroding is { } eroding)
        {
            selection = selection.Where(c => c.IsLowVolumeMarginErosion == eroding);
        }

        var result = await gridQuery.ExecuteAsync(selection.OrderByDescending(c => c.Id), Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<AbcCalculationDto>);
    }
}
