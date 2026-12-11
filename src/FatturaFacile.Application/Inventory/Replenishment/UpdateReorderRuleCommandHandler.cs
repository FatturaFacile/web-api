// <copyright file="UpdateReorderRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Replenishment;

/// <summary>
/// Handles <see cref="UpdateReorderRuleCommand"/> (the legacy "ReplenishmentController::update").
/// </summary>
/// <param name="rules">The reorder rules.</param>
public sealed class UpdateReorderRuleCommandHandler(IRepository<StockReorderRule> rules)
    : IRequestHandler<UpdateReorderRuleCommand, ReorderRuleDto>
{
    /// <inheritdoc/>
    public Task<ReorderRuleDto> Handle(UpdateReorderRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ReorderRuleDto> HandleCoreAsync(UpdateReorderRuleCommand command, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockReorderRule), command.Id);
        var warehouseId = command.WarehouseId.Or(rule.WarehouseId) ?? rule.WarehouseId;
        var itemId = rule.StockItemId;
        var ruleId = rule.Id;
        if (warehouseId != rule.WarehouseId
            && await rules.AnyAsync(r => r.WarehouseId == warehouseId && r.StockItemId == itemId && r.Id != ruleId, cancellationToken).ConfigureAwait(false))
        {
            throw InventoryReplenishmentErrors.AlreadyRuled();
        }

        var minimum = InventoryMath.Quantity(command.MinStockLevel.Or(rule.MinStockLevel) ?? rule.MinStockLevel);
        var point = InventoryMath.Quantity(command.ReorderPoint.Or(rule.ReorderPoint) ?? rule.ReorderPoint);
        var maximum = InventoryMath.Quantity(command.MaxStockLevel.Or(rule.MaxStockLevel) ?? rule.MaxStockLevel);
        ReorderRuleLevels.Ensure(minimum, point, maximum);
        rule.MoveTo(warehouseId);
        rule.SetLevels(minimum, point, maximum, InventoryMath.Quantity(command.EconomicOrderQuantity.Or(rule.EconomicOrderQuantity) ?? rule.EconomicOrderQuantity));
        rule.SetSupply(
            command.LeadTimeDays.Or(rule.LeadTimeDays) ?? rule.LeadTimeDays,
            command.PreferredSupplierId.HasValue ? command.PreferredSupplierId.Value : rule.PreferredSupplierId,
            command.AutoTriggerRequisition.Or(rule.AutoTriggerRequisition) ?? rule.AutoTriggerRequisition);
        rules.Update(rule);
        return ReorderRuleDto.From(rule);
    }
}
