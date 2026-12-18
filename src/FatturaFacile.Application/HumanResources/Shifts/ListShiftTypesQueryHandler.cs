// <copyright file="ListShiftTypesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Handles <see cref="ListShiftTypesQuery"/>.</summary>
/// <param name="types">The shift types.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListShiftTypesQueryHandler(IRepository<ShiftType> types, IGridQuery gridQuery) : IRequestHandler<ListShiftTypesQuery, GridResult<ShiftTypeDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ShiftTypeDto>> Handle(ListShiftTypesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ShiftTypeDto>> HandleCoreAsync(ListShiftTypesQuery request, CancellationToken cancellationToken)
    {
        var query = types.Query().OrderBy(x => x.Code).ThenBy(x => x.Id);
        var result = await gridQuery.ExecuteAsync(query, ShiftListing.Types, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(ShiftViews.TypeOf);
    }
}
