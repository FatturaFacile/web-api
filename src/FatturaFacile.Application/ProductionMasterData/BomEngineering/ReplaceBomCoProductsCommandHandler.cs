// <copyright file="ReplaceBomCoProductsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Boms;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>Replaces the co/by-products of a draft revision.</summary>
/// <param name="boms">The revisions.</param>
/// <param name="items">The items.</param>
/// <param name="coProducts">The secondary outputs.</param>
/// <param name="reader">The revision reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReplaceBomCoProductsCommandHandler(
    IRepository<BillOfMaterials> boms,
    IRepository<ManufacturingItem> items,
    IRepository<ManufacturingBomCoProduct> coProducts,
    BomReader reader,
    IUnitOfWork unitOfWork) : IRequestHandler<ReplaceBomCoProductsCommand, BomCoProductsResultDto>
{
    /// <inheritdoc/>
    public Task<BomCoProductsResultDto> Handle(ReplaceBomCoProductsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BomCoProductsResultDto> HandleCoreAsync(ReplaceBomCoProductsCommand request, CancellationToken cancellationToken)
    {
        var bom = await boms.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.BomNotFound();
        if (bom.IsLocked)
        {
            throw MasterDataErrors.BomLocked();
        }

        if (!string.Equals(bom.Status, ManufacturingVocabulary.Draft, StringComparison.Ordinal))
        {
            throw MasterDataErrors.BomNotDraft(bom.BomNumber, bom.Revision);
        }

        var lines = request.CoProducts.Value!;
        var primary = lines.Any(l => l.ProductItemId.Value == bom.ItemId)
            ? await items.GetByIdAsync(bom.ItemId, cancellationToken).ConfigureAwait(false)
            : null;
        if (primary is not null)
        {
            throw BomEngineeringErrors.CoProductPrimary(primary.ItemCode);
        }

        var total = lines.Sum(l => l.CostAllocationPercentage.Value!.Value);
        if (total > 100m)
        {
            throw BomEngineeringErrors.CoProductShares(total);
        }

        var id = bom.Id;
        foreach (var old in await coProducts.ListAsync(c => c.BomId == id, cancellationToken).ConfigureAwait(false))
        {
            coProducts.Remove(old);
        }

        foreach (var line in lines)
        {
            await coProducts.AddAsync(
                new ManufacturingBomCoProduct
                {
                    BomId = bom.Id,
                    ProductItemId = line.ProductItemId.Value!.Value,
                    ProductType = line.ProductType.Value ?? ManufacturingBomCoProduct.CoProduct,
                    OutputRatioQty = MasterDataRules.Round(line.OutputRatioQty.Value!.Value),
                    CostAllocationPercentage = Math.Round(line.CostAllocationPercentage.Value!.Value, 2, MidpointRounding.AwayFromZero),
                },
                cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var described = await reader.DescribeAsync(bom, cancellationToken).ConfigureAwait(false);
        return new(described, BomCostAllocations.Of(bom, described.CoProducts!));
    }
}
