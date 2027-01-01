// <copyright file="RtiUnitInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The fields of a serialized unit.</summary>
public sealed record RtiUnitInput(
    Guid? RtiContainerTypeId = null,
    string? SerialNumber = null,
    string? QrCode = null,
    string? RfidEpc = null,
    Guid? WarehouseId = null,
    string? Status = null,
    DateOnly? LastInspectionAt = null,
    DateOnly? NextInspectionDueAt = null,
    DateOnly? NextSanitationDueAt = null,
    string? Notes = null);
