// <copyright file="ListResponsibilityCentersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResponsibilityCenters;
using MediatR;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>Handles <see cref="ListResponsibilityCentersQuery"/>.</summary>
/// <param name="centers">The centers.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListResponsibilityCentersQueryHandler(IRepository<ResponsibilityCenter> centers, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListResponsibilityCentersQuery, GridResult<ResponsibilityCenterDto>>
{
    private static readonly GridColumnMap<ResponsibilityCenter> Columns = new GridColumnMap<ResponsibilityCenter>()
        .Add("code", c => c.Code)
        .Add("name", c => c.Name)
        .Add("center_type", c => c.CenterType)
        .Add("currency", c => c.Currency)
        .Add("is_active", c => c.IsActive);

    /// <inheritdoc/>
    public Task<GridResult<ResponsibilityCenterDto>> Handle(ListResponsibilityCentersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ResponsibilityCenterDto>> HandleCoreAsync(ListResponsibilityCentersQuery request, CancellationToken cancellationToken)
    {
        var query = centers.Query();
        if (request.CenterType is { } type)
        {
            query = query.Where(c => c.CenterType == type);
        }

        if (request.IsActive is { } active)
        {
            query = query.Where(c => c.IsActive == active);
        }

        if (request.ParentId is { } parent)
        {
            query = query.Where(c => c.ParentId == parent);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
#pragma warning disable CA1304, CA1311, CA1862, MA0011, S1449 // Translated to SQL lower(): a StringComparison cannot be translated by either provider.
            var term = request.Search.Trim().ToLower();
            query = query.Where(c => c.Code.ToLower().Contains(term) || c.Name.ToLower().Contains(term));
#pragma warning restore CA1304, CA1311, CA1862, MA0011, S1449
        }

        var result = await gridQuery.ExecuteAsync(query.OrderBy(c => c.Code), Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return GridResult.FromValues<ResponsibilityCenterDto>(result.Values!);
        }

        var items = mapper.Map<IReadOnlyList<ResponsibilityCenterDto>>(page.Items);
        return GridResult.FromPage(new GridPagedResult<ResponsibilityCenterDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
