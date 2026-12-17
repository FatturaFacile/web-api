// <copyright file="GetBomCostAllocationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Boms;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>Reads the cost allocation of a revision.</summary>
/// <param name="boms">The revisions.</param>
/// <param name="reader">The revision reader.</param>
public sealed class GetBomCostAllocationQueryHandler(IRepository<BillOfMaterials> boms, BomReader reader) : IRequestHandler<GetBomCostAllocationQuery, BomCostAllocationDto>
{
    /// <inheritdoc/>
    public Task<BomCostAllocationDto> Handle(GetBomCostAllocationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BomCostAllocationDto> HandleCoreAsync(GetBomCostAllocationQuery request, CancellationToken cancellationToken)
    {
        var bom = await boms.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.BomNotFound();
        var described = await reader.DescribeAsync(bom, cancellationToken).ConfigureAwait(false);
        return BomCostAllocations.Of(bom, described.CoProducts!);
    }
}
