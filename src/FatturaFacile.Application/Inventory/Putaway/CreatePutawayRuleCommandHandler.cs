// <copyright file="CreatePutawayRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Putaway;

/// <summary>
/// Handles <see cref="CreatePutawayRuleCommand"/> (the legacy "PutawayController::store").
/// </summary>
/// <param name="rules">The putaway rules.</param>
/// <param name="access">The manager check.</param>
public sealed class CreatePutawayRuleCommandHandler(IRepository<PutawayRule> rules, InventoryManagerAccess access)
    : IRequestHandler<CreatePutawayRuleCommand, PutawayRuleDto>
{
    /// <inheritdoc/>
    public Task<PutawayRuleDto> Handle(CreatePutawayRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PutawayRuleDto> HandleCoreAsync(CreatePutawayRuleCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var rule = new PutawayRule(command.WarehouseId.Value!.Value, command.Strategy.Value!);
        rule.Revise(rule.WarehouseId, rule.Strategy, command.Priority.Value ?? PutawayRule.DefaultPriority, command.IsActive.Value ?? true);
        rule.Scope(command.StockItemId.Value, command.CategoryId.Value, command.AbcClass.Value, command.TemperatureControl.Value, command.PackagingUnit.Value);
        rule.Target(command.TargetZoneId.Value, command.TargetBinId.Value, command.BinType.Value);
        await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        return PutawayRuleDto.From(rule);
    }
}
