// <copyright file="ListBudgetCommitmentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Handles <see cref="ListBudgetCommitmentsQuery"/>.</summary>
/// <param name="commitments">The commitments.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListBudgetCommitmentsQueryHandler(IRepository<BudgetCommitment> commitments, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListBudgetCommitmentsQuery, GridResult<BudgetCommitmentDto>>
{
    private static readonly GridColumnMap<BudgetCommitment> Columns = new GridColumnMap<BudgetCommitment>()
        .Add("commitment_date", c => c.CommitmentDate)
        .Add("amount", c => c.Amount)
        .Add("status", c => c.Status);

    /// <inheritdoc/>
    public Task<GridResult<BudgetCommitmentDto>> Handle(ListBudgetCommitmentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<BudgetCommitmentDto>> HandleCoreAsync(ListBudgetCommitmentsQuery request, CancellationToken cancellationToken)
    {
        var selection = commitments.Query();
        var (status, type) = (request.Status, request.SourceType);
        if (!string.IsNullOrEmpty(status))
        {
            selection = selection.Where(c => c.Status == status);
        }

        if (!string.IsNullOrEmpty(type))
        {
            selection = selection.Where(c => c.SourceType == type);
        }

        if (!string.IsNullOrEmpty(request.FiscalYear))
        {
            var year = int.Parse(request.FiscalYear, CultureInfo.InvariantCulture);
            selection = selection.Where(c => c.FiscalYear == year);
        }

        if (!string.IsNullOrEmpty(request.CostCenterId))
        {
            var center = Guid.Parse(request.CostCenterId, CultureInfo.InvariantCulture);
            selection = selection.Where(c => c.CostCenterId == center);
        }

        if (!string.IsNullOrEmpty(request.ProjectId))
        {
            var project = Guid.Parse(request.ProjectId, CultureInfo.InvariantCulture);
            selection = selection.Where(c => c.ProjectId == project);
        }

        var ordered = selection.OrderByDescending(c => c.CommitmentDate).ThenByDescending(c => c.Id);
        var result = await gridQuery.ExecuteAsync(ordered, Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<BudgetCommitmentDto>);
    }
}
