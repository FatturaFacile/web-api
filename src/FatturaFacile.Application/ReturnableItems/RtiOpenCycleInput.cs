// <copyright file="RtiOpenCycleInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>A new sanitation cycle.</summary>
/// <param name="RtiSerializedUnitId">The rti serialized unit identifier.</param>
/// <param name="CycleType">The cycle type.</param>
/// <param name="Start">The start.</param>
/// <param name="PreviousProductId">The previous product identifier.</param>
/// <param name="PreviousHazardOrAllergen">The previous hazard or allergen.</param>
/// <param name="PerformedBy">The performed by.</param>
/// <param name="Notes">The notes.</param>
public sealed record RtiOpenCycleInput(
    Guid? RtiSerializedUnitId = null,
    string? CycleType = null,
    bool? Start = null,
    Guid? PreviousProductId = null,
    string? PreviousHazardOrAllergen = null,
    string? PerformedBy = null,
    string? Notes = null);
