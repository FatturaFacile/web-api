// <copyright file="SaveOptimizationPolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The save optimization policy command handler.</summary>
/// <param name="store">The store.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class SaveOptimizationPolicyCommandHandler(
    OptimizationPolicyStore store,
    IRepository<Warehouse> warehouses,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock) : IRequestHandler<SaveOptimizationPolicyCommand, PolicyDto>
{
    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<PolicyDto> Handle(SaveOptimizationPolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(OptimizationPolicy policy, SaveOptimizationPolicyCommand c)
    {
        policy.AbcCriterion = c.AbcCriterion ?? policy.AbcCriterion;
        policy.AbcAPct = c.AbcAPct ?? policy.AbcAPct;
        policy.AbcBPct = c.AbcBPct ?? policy.AbcBPct;
        policy.AbcCPct = c.AbcCPct ?? policy.AbcCPct;
        policy.LookbackMonths = c.LookbackMonths ?? policy.LookbackMonths;
        policy.XyzXMaxCv = c.XyzXMaxCv ?? policy.XyzXMaxCv;
        policy.XyzYMaxCv = c.XyzYMaxCv ?? policy.XyzYMaxCv;
        policy.IntermittentZeroRatio = c.IntermittentZeroRatio ?? policy.IntermittentZeroRatio;
        policy.CrostonAlpha = c.CrostonAlpha ?? policy.CrostonAlpha;
        policy.ExcessStockDays = c.ExcessStockDays ?? policy.ExcessStockDays;
        policy.OrderingCost = c.OrderingCost ?? policy.OrderingCost;
        policy.HoldingCostRatePct = c.HoldingCostRatePct ?? policy.HoldingCostRatePct;
        policy.ReviewPeriodDays = c.ReviewPeriodDays ?? policy.ReviewPeriodDays;
        policy.DefaultLeadTimeDays = c.DefaultLeadTimeDays ?? policy.DefaultLeadTimeDays;
        policy.IsActive = c.IsActive ?? policy.IsActive;
        if (c.ServiceLevels is not null)
        {
            policy.ServiceLevels = OptimizationPolicyStore.Merge(policy, c.ServiceLevels);
        }
    }

    private async Task<PolicyDto> HandleCoreAsync(SaveOptimizationPolicyCommand request, CancellationToken cancellationToken)
    {
        var warehouseId = request.WarehouseId;
        if (warehouseId is { } id && !await warehouses.AnyAsync(w => w.Id == id, cancellationToken).ConfigureAwait(false))
        {
            throw OptimizationErrors.Rule("warehouse_unknown");
        }

        var (policy, isNew) = await store.ForUpdateAsync(warehouseId, cancellationToken).ConfigureAwait(false);
        Apply(policy, request);
        if (Math.Abs(policy.AbcAPct + policy.AbcBPct + policy.AbcCPct - 100) > 0.01)
        {
            throw OptimizationErrors.Rule("abc_shares_invalid");
        }

        if (policy.XyzYMaxCv <= policy.XyzXMaxCv)
        {
            throw OptimizationErrors.Rule("xyz_limits_invalid");
        }

        if (isNew)
        {
            policy.CreatedAt = clock.UtcNow;
        }

        await store.StageAsync(policy, isNew, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return OptimizationViews.Policy(policy);
    }
}
