// <copyright file="RtiPickupInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>A new pickup request.</summary>
public sealed record RtiPickupInput(
    string? CounterpartyType = null,
    Guid? CounterpartyId = null,
    DateOnly? RequestedPickupDate = null,
    string? PreferredTimeWindow = null,
    IReadOnlyList<RtiPickupItemInput>? Items = null,
    string? Notes = null);
