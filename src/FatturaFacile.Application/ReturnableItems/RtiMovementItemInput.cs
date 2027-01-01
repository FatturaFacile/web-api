// <copyright file="RtiMovementItemInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>One line of a movement: a scanned unit, or a pool type with a quantity.</summary>
public sealed record RtiMovementItemInput(
    string? Unit = null,
    Guid? ContainerTypeId = null,
    decimal? Quantity = null,
    string? Notes = null,
    bool? Quarantine = null,
    Guid? ContainedProductId = null,
    string? HazardClass = null,
    IReadOnlyList<string>? AllergenFlags = null,
    bool? FoodContact = null);
