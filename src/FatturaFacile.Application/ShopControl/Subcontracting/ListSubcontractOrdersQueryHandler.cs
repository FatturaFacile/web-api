// <copyright file="ListSubcontractOrdersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ShopControl.Subcontracting;

/// <summary>Handles <see cref="ListSubcontractOrdersQuery"/>.</summary>
/// <param name="subcontracts">The subcontract orders.</param>
/// <param name="gridQuery">The grid.</param>
/// <param name="reader">The view builder.</param>
public sealed class ListSubcontractOrdersQueryHandler(IRepository<ManufacturingSubcontractOrder> subcontracts, IGridQuery gridQuery, SubcontractReader reader)
    : IRequestHandler<ListSubcontractOrdersQuery, GridResult<SubcontractOrderDto>>
{
    private static readonly GridColumnMap<ManufacturingSubcontractOrder> Columns = new GridColumnMap<ManufacturingSubcontractOrder>()
        .Add("id", x => x.Id)
        .Add("subcontract_number", x => x.SubcontractNumber)
        .Add("status", x => x.Status)
        .Add("quantity", x => x.Quantity)
        .Add("sent_at", x => x.SentAt)
        .Add("created_at", x => x.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<SubcontractOrderDto>> Handle(ListSubcontractOrdersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<SubcontractOrderDto>> HandleCoreAsync(ListSubcontractOrdersQuery request, CancellationToken cancellationToken)
    {
        var selection = subcontracts.Query();
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            selection = selection.Where(s => s.Status == request.Status);
        }

        if (!string.IsNullOrWhiteSpace(request.ProductionOrderId))
        {
            var orderId = Guid.TryParse(request.ProductionOrderId, out var parsed) ? parsed : Guid.Empty;
            selection = selection.Where(s => s.ProductionOrderId == orderId);
        }

        var ordered = selection.OrderByDescending(s => s.SentAt).ThenByDescending(s => s.Id);
        var result = await gridQuery.ExecuteAsync(ordered, Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return result.Map(_ => new SubcontractOrderDto());
        }

        var described = (await reader.DescribeAllAsync([.. result.Page!.Items], cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.Id);
        return result.Map(o => described[o.Id]);
    }
}
