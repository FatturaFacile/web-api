// <copyright file="RtiGenerateUnitsInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>A batch of numbered units.</summary>
public sealed record RtiGenerateUnitsInput(
    Guid? RtiContainerTypeId = null,
    int? Count = null,
    string? Prefix = null,
    int? Start = null,
    int? Padding = null,
    Guid? WarehouseId = null,
    DateOnly? LastInspectionAt = null,
    DateOnly? NextInspectionDueAt = null,
    string? Notes = null);
