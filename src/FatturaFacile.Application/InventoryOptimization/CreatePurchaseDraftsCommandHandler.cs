// <copyright file="CreatePurchaseDraftsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The create purchase drafts command handler.</summary>
/// <param name="calculations">The calculations.</param>
/// <param name="executions">The executions.</param>
/// <param name="drafter">The drafter.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreatePurchaseDraftsCommandHandler(
    IRepository<SafetyStockCalculation> calculations,
    IRepository<PurchaseDraftExecution> executions,
    RequisitionDrafter drafter,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<CreatePurchaseDraftsCommand, PurchaseDraftResultDto>
{
    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<PurchaseDraftResultDto> Handle(CreatePurchaseDraftsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PurchaseDraftResultDto> HandleCoreAsync(CreatePurchaseDraftsCommand request, CancellationToken cancellationToken)
    {
        var ids = request.CalculationIds!.ToArray();
        var found = await calculations.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        var unknown = ids.Except(found.Select(c => c.Id)).ToList();
        if (unknown.Count > 0)
        {
            throw OptimizationErrors.NotFound("purchase_draft_calculation_unknown");
        }

        var done = (await executions.ListAsync(e => ids.Contains(e.SafetyStockCalculationId), cancellationToken).ConfigureAwait(false))
            .Select(e => e.SafetyStockCalculationId)
            .ToHashSet();
        var invalid = found.Where(c => c.SuggestedPoQty <= 0m || done.Contains(c.Id)).Select(c => c.Id).ToList();
        if (invalid.Count > 0)
        {
            throw OptimizationErrors.Conflict("purchase_draft_not_available", ("ids", string.Join(", ", invalid)));
        }

        var lines = found.Select(c => new RequisitionDraftLine(c.ItemSku + " - " + c.ItemName, c.SuggestedPoQty, c.UnitCost, SupplierId: null)).ToList();
        var requisition = await drafter.CreateAsync("Inventory optimization", "Suggested purchase quantities of the inventory optimization", lines, cancellationToken).ConfigureAwait(false);
        foreach (var calculation in found)
        {
            await executions.AddAsync(
                new PurchaseDraftExecution
                {
                    CreatedAt = clock.UtcNow,
                    SafetyStockCalculationId = calculation.Id,
                    StockItemId = calculation.StockItemId,
                    ItemSku = calculation.ItemSku,
                    ItemName = calculation.ItemName,
                    WarehouseId = calculation.WarehouseId,
                    Quantity = calculation.SuggestedPoQty,
                    EstimatedUnitPrice = calculation.UnitCost,
                    PurchaseRequisitionId = requisition.Id,
                    PurchaseRequisitionNumber = requisition.RequisitionNumber,
                    ExecutedBy = currentUser.UserId,
                },
                cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new PurchaseDraftResultDto(
            requisition.Id,
            requisition.RequisitionNumber,
            found.Count,
            Math.Round(found.Sum(c => c.SuggestedPoQty), 4, MidpointRounding.AwayFromZero),
            Math.Round(found.Sum(c => c.SuggestedPoQty * c.UnitCost), 2, MidpointRounding.AwayFromZero));
    }
}
