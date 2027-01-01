// <copyright file="RtiMovementInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>A dispatch, return, transfer or declaration of loss.</summary>
public sealed record RtiMovementInput(
    string? CounterpartyType = null,
    Guid? CounterpartyId = null,
    Guid? WarehouseId = null,
    DateOnly? MovementDate = null,
    string? LinkedDocumentType = null,
    Guid? LinkedDocumentId = null,
    string? Notes = null,
    Guid? ContainedProductId = null,
    string? HazardClass = null,
    IReadOnlyList<string>? AllergenFlags = null,
    bool? FoodContact = null,
    string? HazardOrAllergenNotes = null,
    IReadOnlyList<RtiMovementItemInput>? Items = null);
