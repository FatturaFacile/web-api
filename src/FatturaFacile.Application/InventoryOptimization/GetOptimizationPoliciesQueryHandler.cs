// <copyright file="GetOptimizationPoliciesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The get optimization policies query handler.</summary>
/// <param name="store">The store.</param>
public sealed class GetOptimizationPoliciesQueryHandler(OptimizationPolicyStore store) : IRequestHandler<GetOptimizationPoliciesQuery, PoliciesDto>
{
    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<PoliciesDto> Handle(GetOptimizationPoliciesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PoliciesDto> HandleCoreAsync(GetOptimizationPoliciesQuery request, CancellationToken cancellationToken)
    {
        var fallback = await store.DefaultAsync(cancellationToken).ConfigureAwait(false);
        var own = await store.WarehousePoliciesAsync(cancellationToken).ConfigureAwait(false);
        return new PoliciesDto(
            OptimizationViews.Policy(fallback),
            [.. own.Where(p => request.WarehouseId is null || p.WarehouseId == request.WarehouseId).Select(OptimizationViews.Policy)]);
    }
}
