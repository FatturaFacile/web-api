// <copyright file="ListBudgetVersionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Versions;

/// <summary>Handles <see cref="ListBudgetVersionsQuery"/>.</summary>
/// <param name="versions">The versions.</param>
/// <param name="gridQuery">The grid.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListBudgetVersionsQueryHandler(IRepository<BudgetVersion> versions, IGridQuery gridQuery, BudgetVersionPresenter presenter)
    : IRequestHandler<ListBudgetVersionsQuery, GridResult<BudgetVersionDto>>
{
    private static readonly GridColumnMap<BudgetVersion> Columns = new GridColumnMap<BudgetVersion>()
        .Add("name", v => v.Name)
        .Add("fiscal_year", v => v.FiscalYear)
        .Add("version_type", v => v.VersionType)
        .Add("status", v => v.Status)
        .Add("currency", v => v.Currency);

    /// <inheritdoc/>
    public Task<GridResult<BudgetVersionDto>> Handle(ListBudgetVersionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private IQueryable<BudgetVersion> Filtered(BudgetVersionFilter filter)
    {
        var selection = versions.Query();
        if (int.TryParse(filter.FiscalYear, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var year))
        {
            selection = selection.Where(v => v.FiscalYear == year);
        }

        if (!string.IsNullOrEmpty(filter.Status))
        {
            selection = selection.Where(v => v.Status == filter.Status);
        }

        if (!string.IsNullOrEmpty(filter.VersionType))
        {
            selection = selection.Where(v => v.VersionType == filter.VersionType);
        }

        return selection;
    }

    private async Task<GridResult<BudgetVersionDto>> HandleCoreAsync(ListBudgetVersionsQuery request, CancellationToken cancellationToken)
    {
        // The identifiers are UUIDv7, so ordering by them is ordering by creation.
        var selection = Filtered(request.Filter).OrderByDescending(v => v.FiscalYear).ThenByDescending(v => v.Id);
        var result = await gridQuery.ExecuteAsync(selection, Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var presented = await presenter.ManyAsync(result.Page?.Items ?? [], cancellationToken).ConfigureAwait(false);
        return result.Map(v => presented[v.Id]);
    }
}
