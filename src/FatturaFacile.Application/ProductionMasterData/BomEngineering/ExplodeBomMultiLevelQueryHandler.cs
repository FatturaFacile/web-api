// <copyright file="ExplodeBomMultiLevelQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>Explodes a revision.</summary>
/// <param name="boms">The revisions.</param>
/// <param name="exploder">The exploder.</param>
/// <param name="clock">The clock.</param>
public sealed class ExplodeBomMultiLevelQueryHandler(IRepository<BillOfMaterials> boms, MultiLevelBomExploder exploder, IDateTimeProvider clock)
    : IRequestHandler<ExplodeBomMultiLevelQuery, BomMultiLevelExplosionDto>
{
    /// <inheritdoc/>
    public Task<BomMultiLevelExplosionDto> Handle(ExplodeBomMultiLevelQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BomMultiLevelExplosionDto> HandleCoreAsync(ExplodeBomMultiLevelQuery request, CancellationToken cancellationToken)
    {
        var bom = await boms.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.BomNotFound();
        return await exploder.ExplodeAsync(
            bom,
            BomAnalysisParameters.Number(request.Quantity) ?? 1m,
            BomAnalysisParameters.Date(request.Date) ?? DateOnly.FromDateTime(clock.UtcNow),
            BomAnalysisParameters.Flag(request.MultiLevel) ?? true,
            BomAnalysisParameters.Flag(request.FlattenPhantoms) ?? true,
            cancellationToken).ConfigureAwait(false);
    }
}
