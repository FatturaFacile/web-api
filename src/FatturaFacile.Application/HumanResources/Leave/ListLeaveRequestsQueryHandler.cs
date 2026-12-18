// <copyright file="ListLeaveRequestsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Handles <see cref="ListLeaveRequestsQuery"/>.</summary>
/// <param name="requests">The requests.</param>
/// <param name="views">The request views.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListLeaveRequestsQueryHandler(IRepository<LeaveRequest> requests, LeaveViews views, IGridQuery gridQuery) : IRequestHandler<ListLeaveRequestsQuery, GridResult<LeaveRequestDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<LeaveRequestDto>> Handle(ListLeaveRequestsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<LeaveRequestDto>> HandleCoreAsync(ListLeaveRequestsQuery request, CancellationToken cancellationToken)
    {
        var result = await gridQuery.ExecuteAsync(requests.Query().OrderByDescending(x => x.CreatedAt), LeaveListing.Requests, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var shown = await views.ViewAsync([.. result.Page?.Items ?? []], cancellationToken).ConfigureAwait(false);
        var byId = shown.ToDictionary(x => x.Id);
        return result.Map(x => byId[x.Id]);
    }
}
