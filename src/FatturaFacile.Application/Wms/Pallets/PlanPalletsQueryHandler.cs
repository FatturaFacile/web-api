// <copyright file="PlanPalletsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// Plans pallets.
/// </summary>
/// <param name="planning">The planning service.</param>
public sealed class PlanPalletsQueryHandler(PalletPlanningService planning) : IRequestHandler<PlanPalletsQuery, PalletPlanDto>
{
    /// <inheritdoc />
    public Task<PalletPlanDto> Handle(PlanPalletsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return planning.PlanAsync(request.Criteria, cancellationToken);
    }
}
