// <copyright file="BillingPlanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.BillingPlans;

/// <summary>
/// A billing plan, as the API returns it (Laravel "BillingPlanResource"; the amounts are decimal strings).
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="ScheduleNumber">The number taken from the series.</param>
/// <param name="SalesOrderId">The billed order.</param>
/// <param name="CustomerId">The customer.</param>
/// <param name="Status">The status ("active", "completed" or "cancelled").</param>
/// <param name="Currency">The currency.</param>
/// <param name="TotalAmount">The total of the items.</param>
/// <param name="BilledAmount">The amount invoiced so far.</param>
/// <param name="RemainingAmount">The amount still to invoice.</param>
/// <param name="StartDate">The earliest target date.</param>
/// <param name="EndDate">The latest target date.</param>
/// <param name="NextBillingDate">The target date of the next item to invoice.</param>
/// <param name="CreatedAt">The creation time.</param>
public sealed record BillingPlanDto(
    Guid Id,
    string ScheduleNumber,
    Guid SalesOrderId,
    Guid CustomerId,
    string Status,
    string Currency,
    [property: FixedScaleDecimal(2)] decimal TotalAmount,
    [property: FixedScaleDecimal(2)] decimal BilledAmount,
    [property: FixedScaleDecimal(2)] decimal RemainingAmount,
    DateOnly StartDate,
    DateOnly? EndDate,
    DateOnly? NextBillingDate,
    DateTime? CreatedAt)
{
    /// <summary>
    /// Gets the items by target date, as the plan was loaded with them.
    /// </summary>
    public IReadOnlyList<BillingPlanItemDto> Items { get; init; } = [];
}
