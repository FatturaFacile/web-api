// <copyright file="SimulateDepreciationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AssetManagement.Runs;

/// <summary>Handles <see cref="SimulateDepreciationQuery"/> (Laravel "DepreciationEngineService::simulateRun").</summary>
/// <param name="engine">The depreciation engine.</param>
public sealed class SimulateDepreciationQueryHandler(DepreciationEngine engine)
    : IRequestHandler<SimulateDepreciationQuery, DepreciationSimulationDto>
{
    /// <inheritdoc/>
    public Task<DepreciationSimulationDto> Handle(SimulateDepreciationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return engine.SimulateAsync(DepreciationRunRequest.From(request), cancellationToken);
    }
}
