// <copyright file="GetSerialGraphQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// Gets the genealogy graph of a serial number (the legacy "StockSerialController::graph").
/// </summary>
/// <param name="Id">The serial number record.</param>
/// <param name="Direction">"backward", "forward" or "both" (the default).</param>
public sealed record GetSerialGraphQuery(Guid Id, string? Direction) : IQuery<LotGraphDto>;
