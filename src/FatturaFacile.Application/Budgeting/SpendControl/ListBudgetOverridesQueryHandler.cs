// <copyright file="ListBudgetOverridesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Handles <see cref="ListBudgetOverridesQuery"/>.</summary>
/// <param name="overrides">The overrides.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListBudgetOverridesQueryHandler(IRepository<BudgetOverride> overrides, IGridQuery gridQuery, BudgetOverridePresenter presenter)
    : IRequestHandler<ListBudgetOverridesQuery, GridResult<BudgetOverrideDto>>
{
    private static readonly GridColumnMap<BudgetOverride> Columns = new GridColumnMap<BudgetOverride>()
        .Add("created_at", o => o.CreatedAt)
        .Add("status", o => o.Status);

    /// <inheritdoc/>
    public Task<GridResult<BudgetOverrideDto>> Handle(ListBudgetOverridesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<BudgetOverrideDto>> HandleCoreAsync(ListBudgetOverridesQuery request, CancellationToken cancellationToken)
    {
        var selection = overrides.Query();
        var (status, scope) = (request.Status, request.Scope);
        if (!string.IsNullOrEmpty(status))
        {
            selection = selection.Where(o => o.Status == status);
        }

        if (!string.IsNullOrEmpty(scope))
        {
            selection = selection.Where(o => o.Scope == scope);
        }

        if (!string.IsNullOrEmpty(request.SourceId))
        {
            var source = Guid.Parse(request.SourceId, CultureInfo.InvariantCulture);
            selection = selection.Where(o => o.SourceId == source);
        }

        var ordered = selection.OrderByDescending(o => o.CreatedAt).ThenByDescending(o => o.Id);
        var result = await gridQuery.ExecuteAsync(ordered, Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(presenter.Present);
    }
}
