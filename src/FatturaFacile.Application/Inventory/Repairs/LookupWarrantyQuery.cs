// <copyright file="LookupWarrantyQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Repairs;

/// <summary>
/// Looks up the warranty of a serial number by its serial number text (the legacy "RepairOrderController::lookup").
/// </summary>
public sealed record LookupWarrantyQuery : IQuery<SerialWarrantyDto>
{
    /// <summary>
    /// Gets the serial number text (required, at most 100 characters).
    /// </summary>
    public Optional<string?> SerialNumber { get; init; }
}
