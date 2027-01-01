// <copyright file="RtiOpenCycleInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>A new sanitation cycle.</summary>
public sealed record RtiOpenCycleInput(
    Guid? RtiSerializedUnitId = null,
    string? CycleType = null,
    bool? Start = null,
    Guid? PreviousProductId = null,
    string? PreviousHazardOrAllergen = null,
    string? PerformedBy = null,
    string? Notes = null);
