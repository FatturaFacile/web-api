// <copyright file="ListOwnLeaveRequestsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Leave;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.SelfService;

/// <summary>Handles <see cref="ListOwnLeaveRequestsQuery"/>.</summary>
/// <param name="own">The own employee.</param>
/// <param name="requests">The requests.</param>
/// <param name="views">The request views.</param>
public sealed class ListOwnLeaveRequestsQueryHandler(OwnEmployee own, IRepository<LeaveRequest> requests, LeaveViews views)
    : IRequestHandler<ListOwnLeaveRequestsQuery, IReadOnlyList<LeaveRequestDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<LeaveRequestDto>> Handle(ListOwnLeaveRequestsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<LeaveRequestDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var id = (await own.GetAsync(cancellationToken).ConfigureAwait(false)).Id;
        var found = await requests.ListAsync(x => x.EmployeeId == id, cancellationToken).ConfigureAwait(false);
        return await views.ViewAsync([.. found.OrderByDescending(x => x.StartDate)], cancellationToken).ConfigureAwait(false);
    }
}
