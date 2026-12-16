// <copyright file="ListBudgetDriversQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Drivers;

/// <summary>Handles <see cref="ListBudgetDriversQuery"/>.</summary>
/// <param name="versions">The versions.</param>
/// <param name="drivers">The drivers.</param>
/// <param name="gridQuery">The grid.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListBudgetDriversQueryHandler(IRepository<BudgetVersion> versions, IRepository<BudgetDriver> drivers, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListBudgetDriversQuery, GridResult<BudgetDriverDto>>
{
    private static readonly GridColumnMap<BudgetDriver> Columns = new GridColumnMap<BudgetDriver>()
        .Add("name", d => d.Name)
        .Add("account_id", d => d.AccountId)
        .Add("spread_method", d => d.SpreadMethod)
        .Add("is_active", d => d.IsActive);

    /// <inheritdoc/>
    public Task<GridResult<BudgetDriverDto>> Handle(ListBudgetDriversQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<BudgetDriverDto>> HandleCoreAsync(ListBudgetDriversQuery request, CancellationToken cancellationToken)
    {
        var versionId = request.VersionId;
        if (!await versions.AnyAsync(v => v.Id == versionId, cancellationToken).ConfigureAwait(false))
        {
            throw BudgetErrors.VersionNotFound();
        }

        var selection = drivers.Query().Where(d => d.VersionId == versionId).OrderBy(d => d.Name).ThenBy(d => d.Id);
        var result = await gridQuery.ExecuteAsync(selection, Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<BudgetDriverDto>);
    }
}
