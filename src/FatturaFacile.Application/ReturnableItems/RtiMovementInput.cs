// <copyright file="RtiMovementInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>A dispatch, return, transfer or declaration of loss.</summary>
/// <param name="CounterpartyType">The counterparty type.</param>
/// <param name="CounterpartyId">The counterparty identifier.</param>
/// <param name="WarehouseId">The warehouse identifier.</param>
/// <param name="MovementDate">The movement date.</param>
/// <param name="LinkedDocumentType">The linked document type.</param>
/// <param name="LinkedDocumentId">The linked document identifier.</param>
/// <param name="Notes">The notes.</param>
/// <param name="ContainedProductId">The contained product identifier.</param>
/// <param name="HazardClass">The hazard class.</param>
/// <param name="AllergenFlags">The allergen flags.</param>
/// <param name="FoodContact">The food contact.</param>
/// <param name="HazardOrAllergenNotes">The hazard or allergen notes.</param>
/// <param name="Items">The items.</param>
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
