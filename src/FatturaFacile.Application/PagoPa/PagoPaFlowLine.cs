// <copyright file="PagoPaFlowLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPa;

/// <summary>One payment line of a flow of the settlement.</summary>
/// <param name="Iuv">The unique payment identifier.</param>
/// <param name="Iur">The unique collection identifier; the one of the flow when the line has none.</param>
/// <param name="AmountCents">What was paid, in cents.</param>
/// <param name="OutcomeCode">The outcome code of the payment.</param>
/// <param name="SettlementDate">The date of the outcome.</param>
public sealed record PagoPaFlowLine(string Iuv, string Iur, long AmountCents, string OutcomeCode, DateOnly? SettlementDate);
