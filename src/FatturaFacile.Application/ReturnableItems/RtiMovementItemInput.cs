// <copyright file="RtiMovementItemInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>One line of a movement: a scanned unit, or a pool type with a quantity.</summary>
/// <param name="Unit">The unit.</param>
/// <param name="ContainerTypeId">The container type identifier.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="Notes">The notes.</param>
/// <param name="Quarantine">The quarantine.</param>
/// <param name="ContainedProductId">The contained product identifier.</param>
/// <param name="HazardClass">The hazard class.</param>
/// <param name="AllergenFlags">The allergen flags.</param>
/// <param name="FoodContact">The food contact.</param>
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
