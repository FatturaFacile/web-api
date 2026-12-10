// <copyright file="IndexationClauseInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.RecurringContracts.Contracts;

/// <summary>
/// The indexation clause of a contract as the client sent it.
/// </summary>
/// <param name="IndexType">The index followed.</param>
/// <param name="BaseIndexValue">The base index value (above zero).</param>
/// <param name="BaseIndexPeriod">The month of the base value ("yyyy-MM").</param>
/// <param name="AdjustmentFrequencyMonths">The months between two adjustments.</param>
/// <param name="PassThroughPercent">The share of the change passed through (0 to 100).</param>
/// <param name="FloorPercent">The lowest change applied.</param>
/// <param name="CapPercent">The highest change applied.</param>
/// <param name="NextAdjustmentDate">The next adjustment day.</param>
public sealed record IndexationClauseInput(
    Optional<string?> IndexType,
    Optional<decimal?> BaseIndexValue,
    Optional<string?> BaseIndexPeriod,
    Optional<int?> AdjustmentFrequencyMonths,
    Optional<decimal?> PassThroughPercent,
    Optional<decimal?> FloorPercent,
    Optional<decimal?> CapPercent,
    Optional<DateOnly?> NextAdjustmentDate);
