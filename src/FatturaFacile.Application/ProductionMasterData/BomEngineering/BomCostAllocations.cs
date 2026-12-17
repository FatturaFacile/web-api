// <copyright file="BomCostAllocations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Boms;
using FatturaFacile.Domain.Manufacturing;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>Derives the cost allocation of a revision.</summary>
public static class BomCostAllocations
{
    /// <summary>Builds the allocation.</summary>
    /// <param name="bom">The revision.</param>
    /// <param name="outputs">The secondary outputs.</param>
    /// <returns>The allocation.</returns>
    public static BomCostAllocationDto Of(BillOfMaterials bom, IReadOnlyList<BomCoProductDto> outputs)
    {
        ArgumentNullException.ThrowIfNull(bom);
        ArgumentNullException.ThrowIfNull(outputs);
        return new(bom.Id, bom.ItemId, 100m - outputs.Sum(o => o.CostAllocationPercentage), outputs, 100m);
    }
}
