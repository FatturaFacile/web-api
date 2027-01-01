// <copyright file="GetOptimizationMatrixQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The get optimization matrix query handler.</summary>
/// <param name="reader">The reader.</param>
/// <param name="store">The store.</param>
public sealed class GetOptimizationMatrixQueryHandler(ClassificationReader reader, OptimizationPolicyStore store) : IRequestHandler<GetOptimizationMatrixQuery, MatrixDto>
{
    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<MatrixDto> Handle(GetOptimizationMatrixQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MatrixDto> HandleCoreAsync(GetOptimizationMatrixQuery request, CancellationToken cancellationToken)
    {
        var rows = await reader.LatestAsync(request.WarehouseId, cancellationToken).ConfigureAwait(false);
        var policy = await store.ForWarehouseAsync(request.WarehouseId, cancellationToken).ConfigureAwait(false);
        var levels = OptimizationPolicyStore.Levels(policy);
        var total = rows.Sum(r => r.StockValue);
        var quadrants = OptimizationVocabulary.Quadrants.Select(quadrant =>
        {
            var own = rows.Where(r => string.Equals(r.CombinedQuadrant, quadrant, StringComparison.Ordinal)).ToList();
            var level = own.Count > 0 ? own.Max(r => r.TargetServiceLevelPct) : levels[quadrant];
            var value = own.Sum(r => r.StockValue);
            return new MatrixQuadrantDto(
                quadrant,
                quadrant[..1],
                quadrant[1..],
                own.Count,
                Math.Round(value, 2, MidpointRounding.AwayFromZero),
                total > 0m ? Math.Round(value / total * 100m, 2, MidpointRounding.AwayFromZero) : 0m,
                level,
                own.Count > 0 ? own.Max(r => r.ZScore) : Math.Round(InverseNormal.ZScoreForServiceLevel(level), 5, MidpointRounding.AwayFromZero),
                own.Count(r => r.IsIntermittentCroston));
        }).ToList();
        return new MatrixDto(
            rows.Count > 0 ? rows[0].PeriodYear : null,
            rows.Count > 0 ? rows[0].PeriodMonth : null,
            rows.Count > 0 ? rows.Max(r => r.CreatedAt) : null,
            request.WarehouseId,
            quadrants,
            rows.Count,
            Math.Round(total, 2, MidpointRounding.AwayFromZero),
            rows.Count(r => r.IsIntermittentCroston));
    }
}
