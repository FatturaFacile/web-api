// <copyright file="SalCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Costing;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>
/// Arithmetic of a SAL progress certificate (Mod 081), in decimals: the cumulative gross earned value is the contract value
/// times the cumulative completion, the gross of the period is its increase over the previous certificates, the advance is
/// recouped in proportion (all of what remains on the final certificate and never more than what remains or the gross of the
/// period), and the guarantee retention is a withholding on payment that does not touch the VAT base.
/// </summary>
public static class SalCalculator
{
    /// <summary>Computes the amounts of a certificate.</summary>
    /// <param name="contractValue">The value of the contract.</param>
    /// <param name="cumulativePercent">The cumulative completion of the certificate.</param>
    /// <param name="previousPercent">The cumulative completion of the previous certificate.</param>
    /// <param name="previousCumulativeGross">The cumulative gross of the previous certificate.</param>
    /// <param name="advanceTotal">The advance of the contract.</param>
    /// <param name="advanceRecouped">The advance already recouped.</param>
    /// <param name="retentionPercent">The guarantee retention percentage.</param>
    /// <returns>The amounts, or <see langword="null"/> when the contract has no value or the completion does not advance within 100%.</returns>
    public static SalFigures? Compute(
        decimal contractValue,
        decimal cumulativePercent,
        decimal previousPercent,
        decimal previousCumulativeGross,
        decimal advanceTotal,
        decimal advanceRecouped,
        decimal retentionPercent)
    {
        if (contractValue <= 0m || cumulativePercent > 100m || cumulativePercent <= previousPercent)
        {
            return null;
        }

        var final = cumulativePercent == 100m;
        var cumulativeGross = CostFigures.Amount(contractValue * (cumulativePercent / 100m));
        var currentGross = CostFigures.Amount(cumulativeGross - previousCumulativeGross);
        var remaining = Math.Max(advanceTotal - advanceRecouped, 0m);
        var proportional = advanceTotal * (currentGross / contractValue);
        var deduction = CostFigures.Amount(Math.Min(final ? remaining : proportional, Math.Min(remaining, currentGross)));
        var retention = CostFigures.Amount(currentGross * (retentionPercent / 100m));
        var invoice = CostFigures.Amount(currentGross - deduction);
        return new SalFigures(cumulativeGross, currentGross, deduction, retention, invoice, CostFigures.Amount(invoice - retention), final);
    }
}
