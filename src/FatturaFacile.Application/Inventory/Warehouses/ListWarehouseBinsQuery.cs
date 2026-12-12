// <copyright file="ListWarehouseBinsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Bins;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Lists the bins of a warehouse with their location and occupancy, ordered by code (the legacy "WarehouseStructureController::bins").
/// </summary>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="ZoneId">The zone to keep.</param>
/// <param name="ZoneFilterRequested">Whether the request named a zone (an unknown or malformed zone keeps no bin).</param>
/// <param name="BinType">The bin type to keep.</param>
public sealed record ListWarehouseBinsQuery(Guid WarehouseId, Guid? ZoneId, bool ZoneFilterRequested, string? BinType) : IQuery<IReadOnlyList<BinDescriptionDto>>;
