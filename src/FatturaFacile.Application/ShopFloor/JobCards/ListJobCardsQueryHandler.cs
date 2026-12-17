// <copyright file="ListJobCardsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ShopFloor.JobCards;

/// <summary>Lists the job cards.</summary>
/// <param name="cards">The cards.</param>
/// <param name="gridQuery">The gridQuery.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListJobCardsQueryHandler(
    IRepository<ManufacturingJobCard> cards,
    IGridQuery gridQuery,
    IMapper mapper) : IRequestHandler<ListJobCardsQuery, GridResult<JobCardDto>>
{
    private static readonly GridColumnMap<ManufacturingJobCard> Columns = new GridColumnMap<ManufacturingJobCard>()
        .Add("id", x => x.Id)
        .Add("execution_number", x => x.ExecutionNumber)
        .Add("status", x => x.Status)
        .Add("started_at", x => x.StartedAt)
        .Add("completed_at", x => x.CompletedAt)
        .Add("created_at", x => x.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<JobCardDto>> Handle(ListJobCardsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<JobCardDto>> HandleCoreAsync(ListJobCardsQuery request, CancellationToken cancellationToken)
    {
        var selection = cards.Query();
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status.Trim();
            selection = selection.Where(c => c.Status == status);
        }

        if (Guid.TryParse(request.ProductionOrderId, out var orderId))
        {
            selection = selection.Where(c => c.ProductionOrderId == orderId);
        }

        var ordered = selection.OrderByDescending(c => c.StartedAt).ThenByDescending(c => c.Id);
        var result = await gridQuery.ExecuteAsync(ordered, Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<JobCardDto>);
    }
}
