// <copyright file="ItalianVatLipeTotals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// The totals of a quarter, as two-decimal text.
/// </summary>
/// <param name="ActiveOperations">The active operations.</param>
/// <param name="PassiveOperations">The passive operations.</param>
/// <param name="OutputVat">The VAT due.</param>
/// <param name="InputVat">The VAT deducted.</param>
/// <param name="Difference">VAT due minus VAT deducted.</param>
/// <param name="PreviousDebit">The previous debit.</param>
/// <param name="PreviousCredit">The credit carried into the quarter.</param>
/// <param name="Interest">The interest.</param>
/// <param name="Balance">The amount to pay.</param>
public sealed record ItalianVatLipeTotals(
    string ActiveOperations,
    string PassiveOperations,
    string OutputVat,
    string InputVat,
    string Difference,
    string PreviousDebit,
    string PreviousCredit,
    string Interest,
    string Balance);
