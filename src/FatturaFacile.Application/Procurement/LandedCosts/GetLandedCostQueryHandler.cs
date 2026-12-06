// <copyright file="GetLandedCostQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Procurement.LandedCosts;

/// <summary>
/// Gets a landed cost with its allocations.
/// </summary>
/// <param name="access">The landed cost access.</param>
public sealed class GetLandedCostQueryHandler(LandedCostAccess access) : IRequestHandler<GetLandedCostQuery, LandedCostDto>
{
    /// <inheritdoc/>
    public Task<LandedCostDto> Handle(GetLandedCostQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LandedCostDto> HandleCoreAsync(GetLandedCostQuery request, CancellationToken cancellationToken)
    {
        var cost = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await access.PresentAsync(cost, cancellationToken).ConfigureAwait(false);
    }
}
