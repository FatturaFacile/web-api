// <copyright file="LandedCostRevaluationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.LandedCosts;

/// <summary>
/// The revaluation an applied landed cost made.
/// </summary>
/// <param name="Id">The revaluation.</param>
/// <param name="TotalInventoryDelta">The change of the stock value.</param>
/// <param name="TotalCogsDelta">The change of the cost of goods sold.</param>
/// <param name="TotalVarianceDelta">The change of the purchase price variance.</param>
/// <param name="JournalEntryId">The ledger entry.</param>
public sealed record LandedCostRevaluationDto(Guid Id, decimal TotalInventoryDelta, decimal TotalCogsDelta, decimal TotalVarianceDelta, Guid? JournalEntryId);
