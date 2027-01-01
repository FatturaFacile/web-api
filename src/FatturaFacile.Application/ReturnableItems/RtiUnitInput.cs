// <copyright file="RtiUnitInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The fields of a serialized unit.</summary>
/// <param name="RtiContainerTypeId">The rti container type identifier.</param>
/// <param name="SerialNumber">The serial number.</param>
/// <param name="QrCode">The qr code.</param>
/// <param name="RfidEpc">The rfid epc.</param>
/// <param name="WarehouseId">The warehouse identifier.</param>
/// <param name="Status">The status.</param>
/// <param name="LastInspectionAt">The last inspection at.</param>
/// <param name="NextInspectionDueAt">The next inspection due at.</param>
/// <param name="NextSanitationDueAt">The next sanitation due at.</param>
/// <param name="Notes">The notes.</param>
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
