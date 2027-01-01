// <copyright file="RecalculateOptimizationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The recalculate optimization command handler.</summary>
/// <param name="runner">The runner.</param>
public sealed class RecalculateOptimizationCommandHandler(OptimizationRunner runner) : IRequestHandler<RecalculateOptimizationCommand, RecalculationSummaryDto>
{
    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<RecalculationSummaryDto> Handle(RecalculateOptimizationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return runner.RunAsync(request.WarehouseId, cancellationToken);
    }
}
