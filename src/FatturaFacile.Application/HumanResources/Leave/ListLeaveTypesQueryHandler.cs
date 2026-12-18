// <copyright file="ListLeaveTypesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Handles <see cref="ListLeaveTypesQuery"/>.</summary>
/// <param name="types">The leave types.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListLeaveTypesQueryHandler(IRepository<LeaveType> types, IGridQuery gridQuery, IMapper mapper) : IRequestHandler<ListLeaveTypesQuery, GridResult<LeaveTypeDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<LeaveTypeDto>> Handle(ListLeaveTypesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<LeaveTypeDto>> HandleCoreAsync(ListLeaveTypesQuery request, CancellationToken cancellationToken)
    {
        var result = await gridQuery.ExecuteAsync(types.Query().OrderBy(x => x.Code), LeaveListing.Types, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<LeaveTypeDto>);
    }
}
