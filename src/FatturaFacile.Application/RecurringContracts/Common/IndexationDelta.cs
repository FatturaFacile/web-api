// <copyright file="IndexationDelta.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RecurringContracts.Common;

/// <summary>
/// The change an index rate causes to the prices of a contract.
/// </summary>
/// <param name="RawPercent">The change of the index in percent.</param>
/// <param name="AppliedPercent">The change applied to the prices in percent, after the pass-through, floor and cap.</param>
/// <param name="OldBase">The index value of the clause before.</param>
/// <param name="TargetValue">The index value of the rate.</param>
public sealed record IndexationDelta(decimal RawPercent, decimal AppliedPercent, decimal OldBase, decimal TargetValue);
