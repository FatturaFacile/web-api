// <copyright file="BillingPlanItemInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BillingPlans;

/// <summary>
/// An item of a billing plan being created, before validation.
/// </summary>
/// <param name="Name">The milestone name (required, at most 150 characters).</param>
/// <param name="Percentage">The share of the net total of the order (greater than zero, at most 100); required without an amount.</param>
/// <param name="Amount">The net amount (greater than zero, at most two decimals); required without a percentage and wins over it.</param>
/// <param name="TargetDate">The date the item is invoiced on or after (required).</param>
/// <param name="MilestoneId">The project milestone the item belongs to.</param>
public sealed record BillingPlanItemInput(
    Optional<string?> Name,
    Optional<decimal?> Percentage,
    Optional<decimal?> Amount,
    Optional<DateOnly?> TargetDate,
    Optional<Guid?> MilestoneId);
