// <copyright file="RtiGenerateUnitsInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>A batch of numbered units.</summary>
/// <param name="RtiContainerTypeId">The rti container type identifier.</param>
/// <param name="Count">The count.</param>
/// <param name="Prefix">The prefix.</param>
/// <param name="Start">The start.</param>
/// <param name="Padding">The padding.</param>
/// <param name="WarehouseId">The warehouse identifier.</param>
/// <param name="LastInspectionAt">The last inspection at.</param>
/// <param name="NextInspectionDueAt">The next inspection due at.</param>
/// <param name="Notes">The notes.</param>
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
