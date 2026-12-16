// <copyright file="ListRollupVersionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ManufacturingCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ManufacturingCosting.Versions;

/// <summary>Handles <see cref="ListRollupVersionsQuery"/>.</summary>
/// <param name="versions">The versions.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListRollupVersionsQueryHandler(IRepository<StandardCostRollupVersion> versions, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListRollupVersionsQuery, GridResult<RollupVersionDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RollupVersionDto>> Handle(ListRollupVersionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RollupVersionDto>> HandleCoreAsync(ListRollupVersionsQuery request, CancellationToken cancellationToken)
    {
        var selection = versions.Query();
        if (!string.IsNullOrEmpty(request.FiscalYear))
        {
            var year = int.Parse(request.FiscalYear, CultureInfo.InvariantCulture);
            selection = selection.Where(v => v.FiscalYear == year);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            selection = selection.Where(v => v.Status == request.Status);
        }

        var ordered = selection.OrderByDescending(v => v.FiscalYear).ThenByDescending(v => v.CreatedAt).ThenByDescending(v => v.Id);
        var columns = new GridColumnMap<StandardCostRollupVersion>()
            .Add("code", v => v.Code)
            .Add("name", v => v.Name)
            .Add("fiscal_year", v => v.FiscalYear)
            .Add("status", v => v.Status)
            .Add("valuation_standard", v => v.ValuationStandard)
            .Add("effective_from", v => v.EffectiveFrom);
        var result = await gridQuery.ExecuteAsync(ordered, columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<RollupVersionDto>);
    }
}
