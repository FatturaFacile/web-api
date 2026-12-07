// <copyright file="ConsolidationOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// What the consolidation of a group produced for a period.
/// </summary>
/// <param name="Balances">The balances of the members in the group currency.</param>
/// <param name="Adjustments">The adjustments with their lines.</param>
/// <param name="Warnings">The warnings.</param>
/// <param name="Totals">The totals of the consolidated statements.</param>
public sealed record ConsolidationOutcome(
    IReadOnlyList<ConsolidationRunBalance> Balances,
    IReadOnlyList<ConsolidatedAdjustment> Adjustments,
    IReadOnlyList<string> Warnings,
    IReadOnlyDictionary<string, object> Totals);
