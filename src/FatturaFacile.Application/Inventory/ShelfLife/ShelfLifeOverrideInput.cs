// <copyright file="ShelfLifeOverrideInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// The exception a manager authorises to a pick that breaks a shelf-life or first-expired-first-out rule.
/// </summary>
/// <param name="ReasonCode">The reason code of the override.</param>
/// <param name="JustificationNotes">The justification (5 to 2000 characters).</param>
/// <param name="AuthorizerId">The supervisor that stands behind the override, when it is not the person who picks.</param>
/// <param name="AuthorizerPassword">The password of the supervisor.</param>
public sealed record ShelfLifeOverrideInput(string? ReasonCode, string? JustificationNotes, Guid? AuthorizerId, string? AuthorizerPassword);
