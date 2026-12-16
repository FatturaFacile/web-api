// <copyright file="ComputeAbcCostingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.IndustrialCosting.Allocation;
using FatturaFacile.Application.IndustrialCosting.Common;
using FatturaFacile.Application.IndustrialCosting.Runs;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>Handles <see cref="ComputeAbcCostingCommand"/>.</summary>
/// <param name="pools">The pools.</param>
/// <param name="runs">The runs.</param>
/// <param name="calculations">The calculations.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ComputeAbcCostingCommandHandler(
    IRepository<AbcActivityPool> pools,
    IRepository<IndustrialAllocationRun> runs,
    IRepository<AbcProductCostCalculation> calculations,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<ComputeAbcCostingCommand, IReadOnlyList<AbcComputedDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<AbcComputedDto>> Handle(ComputeAbcCostingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static AbcDetailDto Detail(AbcBatchCost cost) => new()
    {
        AbcOverhead = cost.Overhead,
        TraditionalOverhead = cost.TraditionalOverhead,
        Revenue = cost.Revenue,
        AbcMarginPct = cost.MarginPct,
        TraditionalMarginPct = cost.TraditionalMarginPct,
        ExcludedSubActivity = cost.Structure.ExcludedSubActivity,
    };

    private static AbcProductCostCalculation Calculation(ComputeAbcCostingCommand request, AbcItemInput item, AbcBatchCost cost)
    {
        var quantity = item.Quantity.Value ?? 0m;
        var direct = (item.DirectMaterial.Value ?? 0m) + (item.DirectLabor.Value ?? 0m) + (item.DirectMachine.Value ?? 0m);
        return new AbcProductCostCalculation
        {
            RunId = request.RunId.Value,
            ProductId = item.ProductId.Value,
            ProductionOrderId = item.ProductionOrderId.Value,
            LotNumber = item.LotNumber.Value,
            ProductFamily = item.ProductFamily.Value,
            CustomerId = item.CustomerId.Value,
            ValuationStrategy = request.AccountingStandard.Value!,
            BatchQuantity = quantity,
            DirectMaterialCost = item.DirectMaterial.Value ?? 0m,
            DirectLaborCost = item.DirectLabor.Value ?? 0m,
            DirectMachineCost = item.DirectMachine.Value ?? 0m,
            IndirectActivitiesJson = RunJson.Write(cost.Activities),
            TotalIndustrialCost = cost.Structure.InventoryCost,
            CommercialAdminOverheadCost = cost.Structure.ExcludedAdminCommercial,
            FullCommercialCost = cost.Structure.FullCost,
            UnitIndustrialCost = quantity > 0m ? CostRounding.Rate(cost.Structure.InventoryCost / quantity) : 0m,
            UnitFullCost = quantity > 0m ? CostRounding.Rate(cost.Structure.FullCost / quantity) : 0m,
            TraditionalUnitCost = quantity > 0m ? CostRounding.Rate((direct + cost.TraditionalOverhead) / quantity) : 0m,
            SellingPrice = item.SellingPrice.Value ?? 0m,
            ContributionMargin1 = cost.Margin1,
            ContributionMargin2 = cost.Margin2,
            ContributionMargin3 = cost.Margin3,
            IsLowVolumeMarginErosion = cost.ErodesMargin,
        };
    }

    private async Task<IReadOnlyList<AbcComputedDto>> HandleCoreAsync(ComputeAbcCostingCommand request, CancellationToken cancellationToken)
    {
        if (request.RunId.Value is { } runId && !await runs.AnyAsync(r => r.Id == runId, cancellationToken).ConfigureAwait(false))
        {
            throw IndustrialCostingErrors.AbcRunMissing();
        }

        var all = await pools.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var byCode = all.ToDictionary(p => p.Code, StringComparer.Ordinal);
        var totalQuantity = request.Items.Sum(i => i.Quantity.Value ?? 0m);
        var traditionalPerUnit = totalQuantity > 0m ? all.Sum(p => p.TotalActivityCost) / totalQuantity : 0m;
        var persist = request.Persist.Value ?? true;
        var computed = new List<(AbcProductCostCalculation Calculation, AbcBatchCost Cost)>(request.Items.Count);
        foreach (var item in request.Items)
        {
            var cost = ActivityCostMath.Cost(request.AccountingStandard.Value!, item, byCode, traditionalPerUnit);
            var calculation = Calculation(request, item, cost);
            if (persist)
            {
                await calculations.AddAsync(calculation, cancellationToken).ConfigureAwait(false);
            }

            computed.Add((calculation, cost));
        }

        if (persist)
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        // Mapped after the save, so that the stored rows carry their timestamps.
        return [.. computed.Select(c => new AbcComputedDto(mapper.Map<AbcCalculationDto>(c.Calculation), Detail(c.Cost)))];
    }
}
