// <copyright file="GenerateCycleCountPlansCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.CountPlans;

/// <summary>
/// Creates or updates one cycle count plan per ABC class for a warehouse (owner or admin), with the cadence of the counting policy.
/// </summary>
public sealed record GenerateCycleCountPlansCommand : ICommand<IReadOnlyList<CycleCountPlanDto>>, ITransactionalRequest
{
    /// <summary>
    /// Gets the warehouse (required, one of the tenant).
    /// </summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>
    /// Gets the zone to limit the plans to.
    /// </summary>
    public Optional<Guid?> WarehouseZoneId { get; init; }

    /// <summary>
    /// Gets a value indicating whether the sessions of the plans freeze the counted stock.
    /// </summary>
    public Optional<bool?> FreezesStock { get; init; }
}
