// <copyright file="ConsolidatedAdjustment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// An adjustment of a run with its lines, ready to be saved.
/// </summary>
/// <param name="Adjustment">The adjustment.</param>
/// <param name="Lines">The lines, in order.</param>
public sealed record ConsolidatedAdjustment(ConsolidationAdjustment Adjustment, IReadOnlyList<ConsolidationAdjustmentLine> Lines);
