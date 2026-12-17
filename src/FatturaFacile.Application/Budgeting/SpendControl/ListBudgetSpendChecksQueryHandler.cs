// <copyright file="ListBudgetSpendChecksQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Handles <see cref="ListBudgetSpendChecksQuery"/>.</summary>
/// <param name="checks">The checks.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListBudgetSpendChecksQueryHandler(IRepository<BudgetSpendCheck> checks, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListBudgetSpendChecksQuery, GridResult<BudgetSpendCheckDto>>
{
    private static readonly GridColumnMap<BudgetSpendCheck> Columns = new GridColumnMap<BudgetSpendCheck>()
        .Add("created_at", c => c.CreatedAt)
        .Add("outcome", c => c.Outcome);

    /// <inheritdoc/>
    public Task<GridResult<BudgetSpendCheckDto>> Handle(ListBudgetSpendChecksQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<BudgetSpendCheckDto>> HandleCoreAsync(ListBudgetSpendChecksQuery request, CancellationToken cancellationToken)
    {
        var selection = checks.Query();
        var (outcome, type) = (request.Outcome, request.SourceType);
        if (!string.IsNullOrEmpty(outcome))
        {
            selection = selection.Where(c => c.Outcome == outcome);
        }

        if (!string.IsNullOrEmpty(type))
        {
            selection = selection.Where(c => c.SourceType == type);
        }

        if (!string.IsNullOrEmpty(request.SourceId))
        {
            var source = Guid.Parse(request.SourceId, CultureInfo.InvariantCulture);
            selection = selection.Where(c => c.SourceId == source);
        }

        if (!string.IsNullOrEmpty(request.CostCenterId))
        {
            var center = Guid.Parse(request.CostCenterId, CultureInfo.InvariantCulture);
            selection = selection.Where(c => c.CostCenterId == center);
        }

        var ordered = selection.OrderByDescending(c => c.CreatedAt).ThenByDescending(c => c.Id);
        var result = await gridQuery.ExecuteAsync(ordered, Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<BudgetSpendCheckDto>);
    }
}
