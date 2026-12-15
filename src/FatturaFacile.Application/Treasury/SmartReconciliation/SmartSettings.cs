// <copyright file="SmartSettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>The tuning of the engine, from the preferences "banking.reconciliation".</summary>
/// <param name="Tolerance">The amount tolerance of an exact match.</param>
/// <param name="MaxFee">The largest bank commission recognised without a declared fee.</param>
/// <param name="AllowPartial">Whether partial settlements are proposed.</param>
/// <param name="FxTolerancePercent">The largest exchange difference, in percent of the balance.</param>
/// <param name="NameSimilarity">The minimum similarity (0-1) of counterpart names.</param>
/// <param name="MinConfidence">Proposals below this confidence are not stored.</param>
/// <param name="AutoApplyConfidence">The confidence from which a unique proposal is applied automatically.</param>
public sealed record SmartSettings(
    decimal Tolerance = 0.05m,
    decimal MaxFee = 15m,
    bool AllowPartial = true,
    decimal FxTolerancePercent = 2m,
    decimal NameSimilarity = 0.85m,
    int MinConfidence = 50,
    int AutoApplyConfidence = 95);
