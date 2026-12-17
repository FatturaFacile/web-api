// <copyright file="ListQualityPlansQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ShopControl.Quality;

/// <summary>Handles <see cref="ListQualityPlansQuery"/>.</summary>
/// <param name="plans">The plans.</param>
/// <param name="gridQuery">The grid.</param>
/// <param name="reader">The view builder.</param>
public sealed class ListQualityPlansQueryHandler(IRepository<ManufacturingQualityPlan> plans, IGridQuery gridQuery, QualityPlanReader reader)
    : IRequestHandler<ListQualityPlansQuery, GridResult<ProductionQualityPlanDto>>
{
    private static readonly GridColumnMap<ManufacturingQualityPlan> Columns = new GridColumnMap<ManufacturingQualityPlan>()
        .Add("id", x => x.Id)
        .Add("plan_code", x => x.PlanCode)
        .Add("name", x => x.Name)
        .Add("inspection_type", x => x.InspectionType)
        .Add("is_active", x => x.IsActive)
        .Add("created_at", x => x.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<ProductionQualityPlanDto>> Handle(ListQualityPlansQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ProductionQualityPlanDto>> HandleCoreAsync(ListQualityPlansQuery request, CancellationToken cancellationToken)
    {
        var ordered = plans.Query().OrderBy(p => p.PlanCode).ThenBy(p => p.Id);
        var result = await gridQuery.ExecuteAsync(ordered, Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return result.Map(_ => new ProductionQualityPlanDto());
        }

        var described = (await reader.DescribeAllAsync([.. result.Page!.Items], cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.Id);
        return result.Map(p => described[p.Id]);
    }
}
