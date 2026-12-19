// <copyright file="TravelExpenseLinkDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Travel;

/// <summary>The link between a trip and an expense as returned to clients.</summary>
/// <param name="TripId">The trip.</param>
/// <param name="ExpenseId">The expense.</param>
public sealed record TravelExpenseLinkDto(Guid TripId, Guid ExpenseId);
