// <copyright file="UpdatePutawayRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Putaway;

/// <summary>
/// Handles <see cref="UpdatePutawayRuleCommand"/> (the legacy "PutawayController::update").
/// </summary>
/// <param name="rules">The putaway rules.</param>
/// <param name="access">The manager check.</param>
public sealed class UpdatePutawayRuleCommandHandler(IRepository<PutawayRule> rules, InventoryManagerAccess access)
    : IRequestHandler<UpdatePutawayRuleCommand, PutawayRuleDto>
{
    /// <inheritdoc/>
    public Task<PutawayRuleDto> Handle(UpdatePutawayRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PutawayRuleDto> HandleCoreAsync(UpdatePutawayRuleCommand command, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(PutawayRule), command.Id);
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        rule.Revise(
            command.WarehouseId.Or(rule.WarehouseId) ?? rule.WarehouseId,
            command.Strategy.Or(rule.Strategy) ?? rule.Strategy,
            command.Priority.Or(rule.Priority) ?? rule.Priority,
            command.IsActive.Or(rule.IsActive) ?? rule.IsActive);
        rule.Scope(
            command.StockItemId.Or(rule.StockItemId),
            command.CategoryId.Or(rule.CategoryId),
            command.AbcClass.Or(rule.AbcClass),
            command.TemperatureControl.Or(rule.TemperatureControl),
            command.PackagingUnit.Or(rule.PackagingUnit));
        rule.Target(command.TargetZoneId.Or(rule.TargetZoneId), command.TargetBinId.Or(rule.TargetBinId), command.BinType.Or(rule.BinType));
        rules.Update(rule);
        return PutawayRuleDto.From(rule);
    }
}
