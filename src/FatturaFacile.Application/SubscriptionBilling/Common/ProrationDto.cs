// <copyright file="ProrationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// The proration of a plan or quantity change against the billed period that contains its effective day.
/// </summary>
/// <param name="BilledPeriodStart">The first day of the billed period, or <see langword="null"/> when none is billed.</param>
/// <param name="BilledPeriodEnd">The last day of the billed period, or <see langword="null"/> when none is billed.</param>
/// <param name="RemainingDays">The days left in the billed period from the effective day.</param>
/// <param name="TotalPeriodDays">The days of the billed period.</param>
/// <param name="CurrentPeriodAmount">The recurring amount of one period now.</param>
/// <param name="NewPeriodAmount">The recurring amount of one period after the change.</param>
/// <param name="NetProration">The amount to invoice (positive) or to credit (negative) for the rest of the billed period.</param>
public sealed record ProrationDto(
    DateOnly? BilledPeriodStart,
    DateOnly? BilledPeriodEnd,
    int RemainingDays,
    int TotalPeriodDays,
    decimal CurrentPeriodAmount,
    decimal NewPeriodAmount,
    decimal NetProration);
