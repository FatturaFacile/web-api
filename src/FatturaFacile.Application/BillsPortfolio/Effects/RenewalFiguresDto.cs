// <copyright file="RenewalFiguresDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BillsPortfolio;

namespace FatturaFacile.Application.BillsPortfolio.Effects;

/// <summary>The figures of a renewal.</summary>
/// <param name="OriginalAmount">The nominal of the renewed effect.</param>
/// <param name="ChargesAmount">The costs of the open protest cases.</param>
/// <param name="BalanceAmount">The nominal plus the costs.</param>
/// <param name="PartialPaymentAmount">The payment on account.</param>
/// <param name="ResidualAmount">What is left after the payment.</param>
/// <param name="InterestRatePercentage">The yearly rate.</param>
/// <param name="DeferralDays">The days of deferral.</param>
/// <param name="InterestAmount">The deferral interest.</param>
/// <param name="NewAmount">The amount of the new bill.</param>
/// <param name="NewDueDate">The new due date.</param>
/// <param name="Stamp">The stamp duty of the new bill.</param>
public sealed record RenewalFiguresDto(
    decimal OriginalAmount,
    decimal ChargesAmount,
    decimal BalanceAmount,
    decimal PartialPaymentAmount,
    decimal ResidualAmount,
    decimal InterestRatePercentage,
    int DeferralDays,
    decimal InterestAmount,
    decimal NewAmount,
    DateOnly NewDueDate,
    StampAssessment Stamp);
