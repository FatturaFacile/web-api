// <copyright file="ListLeaveAccrualPoliciesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Handles <see cref="ListLeaveAccrualPoliciesQuery"/>.</summary>
/// <param name="policies">The policies.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListLeaveAccrualPoliciesQueryHandler(IRepository<LeaveAccrualPolicy> policies, IGridQuery gridQuery, IMapper mapper) : IRequestHandler<ListLeaveAccrualPoliciesQuery, GridResult<LeaveAccrualPolicyDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<LeaveAccrualPolicyDto>> Handle(ListLeaveAccrualPoliciesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<LeaveAccrualPolicyDto>> HandleCoreAsync(ListLeaveAccrualPoliciesQuery request, CancellationToken cancellationToken)
    {
        var result = await gridQuery.ExecuteAsync(policies.Query().OrderBy(x => x.Code), LeaveListing.Policies, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<LeaveAccrualPolicyDto>);
    }
}
