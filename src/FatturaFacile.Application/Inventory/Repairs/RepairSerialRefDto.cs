// <copyright file="RepairSerialRefDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Repairs;

/// <summary>
/// The serial number a repair is about.
/// </summary>
/// <param name="Id">The serial number record.</param>
/// <param name="SerialNumber">The serial number text.</param>
/// <param name="Status">The status of the serial number.</param>
public sealed record RepairSerialRefDto(Guid Id, string SerialNumber, string Status);
