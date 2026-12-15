// <copyright file="AmountAssessor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>
/// Decides whether and how a movement settles a balance: within the tolerance it is exact; a shortfall up to the maximum fee on an
/// incoming movement without declared charges is a commission; a document in another currency is converted and the difference up to
/// the FX tolerance is an exchange difference; any other shortfall is partial when allowed; an excess is never proposed.
/// </summary>
public static class AmountAssessor
{
    /// <summary>Assesses a movement against a balance.</summary>
    /// <param name="movement">The movement.</param>
    /// <param name="documentCurrency">The currency of the document.</param>
    /// <param name="due">The open balance in that currency.</param>
    /// <param name="rate">The rate from the movement currency to the document currency; ignored when they are the same.</param>
    /// <param name="settings">The tolerances.</param>
    /// <returns>The assessment, or <see langword="null"/> when the movement cannot settle the document.</returns>
    public static AmountAssessment? Assess(StatementMovement movement, string documentCurrency, decimal due, decimal? rate, SmartSettings settings)
    {
        ArgumentNullException.ThrowIfNull(movement);
        ArgumentException.ThrowIfNullOrWhiteSpace(documentCurrency);
        ArgumentNullException.ThrowIfNull(settings);
        var balance = Round(due);
        var same = string.Equals(movement.Currency, documentCurrency, StringComparison.OrdinalIgnoreCase);
        var found = same ? SameCurrency(movement, balance, settings) : Foreign(movement, balance, rate, settings);
        return balance <= 0m ? null : found;
    }

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private static AmountAssessment? SameCurrency(StatementMovement movement, decimal due, SmartSettings settings)
    {
        var fee = movement.IsCredit ? movement.Fee : 0m;
        var gross = movement.Amount + fee;
        var difference = due - gross;
        if (Math.Abs(difference) <= settings.Tolerance)
        {
            return new AmountAssessment(AssessmentKinds.Exact, due, fee, 0m, 0m);
        }

        if (difference < 0m)
        {
            return null;
        }

        var partial = settings.AllowPartial ? new AmountAssessment(AssessmentKinds.Partial, gross, fee, 0m, difference) : null;
        var commission = movement.IsCredit && movement.Fee == 0m && difference <= settings.MaxFee;
        return commission ? new AmountAssessment(AssessmentKinds.FeeTolerance, due, difference, 0m, 0m) : partial;
    }

    private static AmountAssessment? Foreign(StatementMovement movement, decimal due, decimal? rate, SmartSettings settings)
    {
        if (due <= 0m || rate is not { } factor || factor <= 0m)
        {
            return null;
        }

        var net = Round(movement.Amount * factor);
        var fee = Round(movement.Fee * factor);

        // What the bank really moved, in the currency of the document.
        var moved = movement.IsCredit ? net + fee : net;
        var gain = movement.IsCredit ? moved - due : due - moved;
        return Math.Abs(gain) / due * 100m > settings.FxTolerancePercent
            ? null
            : new AmountAssessment(AssessmentKinds.Fx, due, fee, gain, 0m, factor);
    }
}
