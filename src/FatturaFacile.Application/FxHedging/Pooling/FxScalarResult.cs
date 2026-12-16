// <copyright file="FxScalarResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>The figures of the scalar statement of a period.</summary>
/// <param name="Intervals">The intervals.</param>
/// <param name="CreditorNumbers">The credit numbers (numeri creditori).</param>
/// <param name="DebtorNumbers">The debit numbers (numeri debitori), as a positive figure.</param>
/// <param name="CreditInterest">The interest on the credit numbers at the lending rate.</param>
/// <param name="DebitInterest">The interest on the debit numbers at the borrowing rate.</param>
/// <param name="NetInterest">The credit interest less the debit interest.</param>
/// <param name="ClosingBalance">The balance at the end of the period.</param>
public sealed record FxScalarResult(
    IReadOnlyList<FxScalarInterval> Intervals,
    decimal CreditorNumbers,
    decimal DebtorNumbers,
    decimal CreditInterest,
    decimal DebitInterest,
    decimal NetInterest,
    decimal ClosingBalance);
