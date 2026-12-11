// <copyright file="CreateReorderRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Replenishment;

/// <summary>
/// Handles <see cref="CreateReorderRuleCommand"/> (the legacy "ReplenishmentController::store").
/// </summary>
/// <param name="rules">The reorder rules.</param>
/// <param name="warehouses">The warehouses.</param>
public sealed class CreateReorderRuleCommandHandler(IRepository<StockReorderRule> rules, IRepository<Warehouse> warehouses)
    : IRequestHandler<CreateReorderRuleCommand, ReorderRuleDto>
{
    /// <inheritdoc/>
    public Task<ReorderRuleDto> Handle(CreateReorderRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ReorderRuleDto> HandleCoreAsync(CreateReorderRuleCommand command, CancellationToken cancellationToken)
    {
        var warehouseId = command.WarehouseId.Value!.Value;
        var itemId = command.StockItemId.Value!.Value;
        var warehouse = await warehouses.GetByIdAsync(warehouseId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Warehouse), warehouseId);
        if (await rules.AnyAsync(r => r.WarehouseId == warehouseId && r.StockItemId == itemId, cancellationToken).ConfigureAwait(false))
        {
            throw InventoryReplenishmentErrors.AlreadyRuled();
        }

        var minimum = InventoryMath.Quantity(command.MinStockLevel.Value!.Value);
        var point = InventoryMath.Quantity(command.ReorderPoint.Value!.Value);
        var maximum = InventoryMath.Quantity(command.MaxStockLevel.Value!.Value);
        ReorderRuleLevels.Ensure(minimum, point, maximum);
        var rule = new StockReorderRule(warehouseId, itemId);
        rule.AssignCompany(warehouse.CompanyId);
        rule.SetLevels(minimum, point, maximum, InventoryMath.Quantity(command.EconomicOrderQuantity.Value!.Value));
        rule.SetSupply(command.LeadTimeDays.Value ?? StockReorderRule.DefaultLeadTimeDays, command.PreferredSupplierId.Value, command.AutoTriggerRequisition.Value ?? true);
        await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        return ReorderRuleDto.From(rule);
    }
}
