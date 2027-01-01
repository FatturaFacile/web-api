// <copyright file="OwnStatementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The own statement dto.</summary>
/// <param name="RunId">The run id.</param>
/// <param name="ConsortiumCode">The consortium code.</param>
/// <param name="ConsortiumName">The consortium name.</param>
/// <param name="CoordinatorName">The coordinator name.</param>
/// <param name="RunDate">The run date.</param>
/// <param name="Status">The status.</param>
/// <param name="Currency">The currency.</param>
/// <param name="DemandQuantity">The demand quantity.</param>
/// <param name="BaseAmount">The base amount.</param>
/// <param name="Amount">The amount.</param>
/// <param name="SavingsAmount">The savings amount.</param>
public sealed record OwnStatementDto(
    Guid RunId,
    string ConsortiumCode,
    string ConsortiumName,
    string? CoordinatorName,
    DateOnly RunDate,
    string Status,
    string Currency,
    decimal DemandQuantity,
    decimal BaseAmount,
    decimal Amount,
    decimal SavingsAmount);
