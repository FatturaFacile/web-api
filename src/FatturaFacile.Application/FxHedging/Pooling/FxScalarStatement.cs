// <copyright file="FxScalarStatement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FxHedging;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>The scalar statement of a participant for a period, with the movements and the rates it was computed from.</summary>
/// <param name="Participant">The participant.</param>
/// <param name="From">The first day of the period.</param>
/// <param name="To">The last day of the period.</param>
/// <param name="OpeningBalance">The balance the day before the period.</param>
/// <param name="Movements">The movements of the period.</param>
/// <param name="CreditRate">The lending rate, in percent.</param>
/// <param name="DebitRate">The borrowing rate, in percent.</param>
/// <param name="Result">The figures.</param>
public sealed record FxScalarStatement(
    FxCashPoolParticipant Participant,
    DateOnly From,
    DateOnly To,
    decimal OpeningBalance,
    IReadOnlyList<FxCashPoolScalarEntry> Movements,
    decimal CreditRate,
    decimal DebitRate,
    FxScalarResult Result);
