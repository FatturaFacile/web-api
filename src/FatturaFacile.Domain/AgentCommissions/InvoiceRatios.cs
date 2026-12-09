// <copyright file="InvoiceRatios.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// The shares of an invoice that are credited, collected and reconciled with the bank.
/// </summary>
/// <param name="Credit">The share of the gross total that credit notes (or voiding) cancel, from zero to one.</param>
/// <param name="Collected">The share of the amount due that was collected, from zero to one.</param>
/// <param name="Reconciled">The share of the amount due that was collected and reconciled, from zero to one.</param>
public readonly record struct InvoiceRatios(decimal Credit, decimal Collected, decimal Reconciled)
{
    /// <summary>Calculates the shares of an invoice.</summary>
    /// <param name="gross">The gross total, at least zero.</param>
    /// <param name="credited">The gross amount cancelled by credit notes (the whole gross when the invoice is voided).</param>
    /// <param name="collected">The money received on the invoice.</param>
    /// <param name="reconciled">The money received whose bank line is reconciled.</param>
    /// <returns>The shares.</returns>
    public static InvoiceRatios Of(decimal gross, decimal credited, decimal collected, decimal reconciled)
    {
        var credit = gross > 0m ? Math.Min(1m, credited / gross) : 0m;
        var due = Math.Max(0m, gross - credited);
        return due > 0m
            ? new InvoiceRatios(credit, CommissionMath.Fraction(collected / due), CommissionMath.Fraction(reconciled / due))
            : new InvoiceRatios(credit, 0m, 0m);
    }
}
