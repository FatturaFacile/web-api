// <copyright file="ListPoliciesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Handles <see cref="ListPoliciesQuery"/>.</summary>
/// <param name="policies">The policies.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPoliciesQueryHandler(IRepository<LmEntitlementPolicy> policies, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListPoliciesQuery, GridResult<LmPolicyDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<LmPolicyDto>> Handle(ListPoliciesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<LmPolicyDto>> HandleCoreAsync(ListPoliciesQuery request, CancellationToken cancellationToken)
    {
        var query = policies.Query();
        if (!string.IsNullOrEmpty(request.Country))
        {
            var country = request.Country.ToUpperInvariant();
            query = query.Where(x => x.Country == country);
        }

        if (!string.IsNullOrEmpty(request.LeaveType))
        {
            var leaveType = request.LeaveType;
            query = query.Where(x => x.LeaveType == leaveType);
        }

        var ordered = query.OrderBy(x => x.Country).ThenBy(x => x.LeaveType).ThenBy(x => x.Code);
        var result = await gridQuery.ExecuteAsync(ordered, LmListing.Policies, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<LmPolicyDto>);
    }
}
