// <copyright file="RtiPickupInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>A new pickup request.</summary>
/// <param name="CounterpartyType">The counterparty type.</param>
/// <param name="CounterpartyId">The counterparty identifier.</param>
/// <param name="RequestedPickupDate">The requested pickup date.</param>
/// <param name="PreferredTimeWindow">The preferred time window.</param>
/// <param name="Items">The items.</param>
/// <param name="Notes">The notes.</param>
public sealed record RtiPickupInput(
    string? CounterpartyType = null,
    Guid? CounterpartyId = null,
    DateOnly? RequestedPickupDate = null,
    string? PreferredTimeWindow = null,
    IReadOnlyList<RtiPickupItemInput>? Items = null,
    string? Notes = null);
