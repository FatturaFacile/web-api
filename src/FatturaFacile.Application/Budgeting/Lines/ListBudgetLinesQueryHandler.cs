// <copyright file="ListBudgetLinesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Lines;

/// <summary>Handles <see cref="ListBudgetLinesQuery"/>.</summary>
/// <param name="versions">The versions.</param>
/// <param name="lines">The lines.</param>
/// <param name="gridQuery">The grid.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListBudgetLinesQueryHandler(IRepository<BudgetVersion> versions, IRepository<BudgetLine> lines, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListBudgetLinesQuery, GridResult<BudgetLineDto>>
{
    private static readonly GridColumnMap<BudgetLine> Columns = new GridColumnMap<BudgetLine>()
        .Add("account_id", l => l.AccountId)
        .Add("cost_center_id", l => l.CostCenterId)
        .Add("project_id", l => l.ProjectId)
        .Add("period", l => l.Period)
        .Add("amount", l => l.Amount)
        .Add("source", l => l.Source);

    /// <inheritdoc/>
    public Task<GridResult<BudgetLineDto>> Handle(ListBudgetLinesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private IQueryable<BudgetLine> Filtered(Guid versionId, BudgetLineFilter filter)
    {
        var selection = lines.Query().Where(l => l.VersionId == versionId);
        if (Guid.TryParse(filter.AccountId, out var accountId))
        {
            selection = selection.Where(l => l.AccountId == accountId);
        }

        if (Guid.TryParse(filter.CostCenterId, out var costCenterId))
        {
            selection = selection.Where(l => l.CostCenterId == costCenterId);
        }

        if (Guid.TryParse(filter.ProjectId, out var projectId))
        {
            selection = selection.Where(l => l.ProjectId == projectId);
        }

        if (int.TryParse(filter.Period, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var period))
        {
            selection = selection.Where(l => l.Period == period);
        }

        return selection;
    }

    private async Task<GridResult<BudgetLineDto>> HandleCoreAsync(ListBudgetLinesQuery request, CancellationToken cancellationToken)
    {
        var versionId = request.VersionId;
        if (!await versions.AnyAsync(v => v.Id == versionId, cancellationToken).ConfigureAwait(false))
        {
            throw BudgetErrors.VersionNotFound();
        }

        var selection = Filtered(versionId, request.Filter).OrderBy(l => l.AccountId).ThenBy(l => l.Period);
        var result = await gridQuery.ExecuteAsync(selection, Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<BudgetLineDto>);
    }
}
