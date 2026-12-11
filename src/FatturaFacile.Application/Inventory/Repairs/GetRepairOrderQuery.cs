// <copyright file="GetRepairOrderQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Repairs;

/// <summary>
/// Gets a repair order with its spare parts and its serial number (the legacy "RepairOrderController::show").
/// </summary>
/// <param name="Id">The repair.</param>
public sealed record GetRepairOrderQuery(Guid Id) : IQuery<RepairOrderDto>;
