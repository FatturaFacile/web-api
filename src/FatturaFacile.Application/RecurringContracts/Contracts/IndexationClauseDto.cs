// <copyright file="IndexationClauseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RecurringContracts.Contracts;

/// <summary>
/// An indexation clause as the API returns it.
/// </summary>
/// <param name="Id">The clause.</param>
/// <param name="RecurringContractId">The contract.</param>
/// <param name="IndexType">The index followed.</param>
/// <param name="BaseIndexValue">The base index value.</param>
/// <param name="BaseIndexPeriod">The month of the base value.</param>
/// <param name="AdjustmentFrequencyMonths">The months between two adjustments.</param>
/// <param name="PassThroughPercent">The share passed through, in percent.</param>
/// <param name="FloorPercent">The lowest change applied.</param>
/// <param name="CapPercent">The highest change applied.</param>
/// <param name="NextAdjustmentDate">The next adjustment day.</param>
/// <param name="LastAdjustedAt">When the prices were last adjusted.</param>
/// <param name="IsActive">Whether the clause is in force.</param>
public sealed record IndexationClauseDto(
    Guid Id,
    Guid RecurringContractId,
    string IndexType,
    string BaseIndexValue,
    string BaseIndexPeriod,
    int AdjustmentFrequencyMonths,
    string PassThroughPercent,
    string? FloorPercent,
    string? CapPercent,
    DateOnly NextAdjustmentDate,
    DateTime? LastAdjustedAt,
    bool IsActive);
