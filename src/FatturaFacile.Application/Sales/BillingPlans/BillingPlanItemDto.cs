// <copyright file="BillingPlanItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.BillingPlans;

/// <summary>
/// An item of a billing plan, as the API returns it (Laravel "BillingPlanResource"; the amounts are decimal strings).
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Name">The name of the milestone.</param>
/// <param name="MilestoneId">The project milestone.</param>
/// <param name="Percentage">The share of the net total of the order the item was stated as.</param>
/// <param name="Amount">The net amount to invoice.</param>
/// <param name="TargetDate">The date from which the item can be invoiced.</param>
/// <param name="Status">The status ("pending", "invoiced" or "cancelled").</param>
/// <param name="InvoiceId">The invoice issued for the item.</param>
/// <param name="InvoicedAt">The time the item was invoiced.</param>
public sealed record BillingPlanItemDto(
    Guid Id,
    string Name,
    Guid? MilestoneId,
    [property: FixedScaleDecimal(2)] decimal? Percentage,
    [property: FixedScaleDecimal(2)] decimal Amount,
    DateOnly TargetDate,
    string Status,
    Guid? InvoiceId,
    DateTime? InvoicedAt);
