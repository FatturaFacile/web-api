// <copyright file="ListInspectionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ShopControl.Quality;

/// <summary>Handles <see cref="ListInspectionsQuery"/>.</summary>
/// <param name="inspections">The inspections.</param>
/// <param name="gridQuery">The grid.</param>
/// <param name="reader">The view builder.</param>
public sealed class ListInspectionsQueryHandler(IRepository<ManufacturingQualityInspection> inspections, IGridQuery gridQuery, InspectionReader reader)
    : IRequestHandler<ListInspectionsQuery, GridResult<ProductionInspectionDto>>
{
    private static readonly GridColumnMap<ManufacturingQualityInspection> Columns = new GridColumnMap<ManufacturingQualityInspection>()
        .Add("id", x => x.Id)
        .Add("inspection_number", x => x.InspectionNumber)
        .Add("inspection_point", x => x.InspectionPoint)
        .Add("status", x => x.Status)
        .Add("inspected_at", x => x.InspectedAt)
        .Add("created_at", x => x.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<ProductionInspectionDto>> Handle(ListInspectionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ProductionInspectionDto>> HandleCoreAsync(ListInspectionsQuery request, CancellationToken cancellationToken)
    {
        var selection = inspections.Query();
        if (!string.IsNullOrWhiteSpace(request.ProductionOrderId))
        {
            var orderId = Guid.TryParse(request.ProductionOrderId, out var parsed) ? parsed : Guid.Empty;
            selection = selection.Where(i => i.ProductionOrderId == orderId);
        }

        if (!string.IsNullOrWhiteSpace(request.InspectionPoint))
        {
            selection = selection.Where(i => i.InspectionPoint == request.InspectionPoint);
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            selection = selection.Where(i => i.Status == request.Status);
        }

        var ordered = selection.OrderByDescending(i => i.InspectedAt).ThenByDescending(i => i.Id);
        var result = await gridQuery.ExecuteAsync(ordered, Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(reader.Describe);
    }
}
