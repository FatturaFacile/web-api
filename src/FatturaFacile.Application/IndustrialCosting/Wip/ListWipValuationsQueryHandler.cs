// <copyright file="ListWipValuationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.IndustrialCosting.Wip;

/// <summary>Handles <see cref="ListWipValuationsQuery"/>.</summary>
/// <param name="valuations">The valuation lines.</param>
/// <param name="gridQuery">The grid.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListWipValuationsQueryHandler(IRepository<WipInventoryValuation> valuations, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListWipValuationsQuery, GridResult<WipValuationDto>>
{
    private static readonly GridColumnMap<WipInventoryValuation> Columns = new GridColumnMap<WipInventoryValuation>()
        .Add("item_type", v => v.ItemType)
        .Add("product_label", v => v.ProductLabel)
        .Add("accounting_standard", v => v.AccountingStandard);

    /// <inheritdoc/>
    public Task<GridResult<WipValuationDto>> Handle(ListWipValuationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<WipValuationDto>> HandleCoreAsync(ListWipValuationsQuery request, CancellationToken cancellationToken)
    {
        var selection = valuations.Query();
        if (request.FiscalYear is { } year)
        {
            selection = selection.Where(v => v.FiscalYear == year);
        }

        if (request.Month is { } month)
        {
            selection = selection.Where(v => v.PeriodMonth == month);
        }

        if (!string.IsNullOrEmpty(request.Standard))
        {
            selection = selection.Where(v => v.AccountingStandard == request.Standard);
        }

        var ordered = selection.OrderBy(v => v.ItemType).ThenBy(v => v.ProductLabel).ThenBy(v => v.Id);
        var result = await gridQuery.ExecuteAsync(ordered, Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<WipValuationDto>);
    }
}
