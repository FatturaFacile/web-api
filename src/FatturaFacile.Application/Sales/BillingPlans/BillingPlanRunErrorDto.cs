// <copyright file="BillingPlanRunErrorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.BillingPlans;

/// <summary>
/// A billing plan item the run could not invoice.
/// </summary>
/// <param name="BillingPlanId">The plan of the item.</param>
/// <param name="ItemId">The item.</param>
/// <param name="Message">Why the item was refused.</param>
public sealed record BillingPlanRunErrorDto(Guid BillingPlanId, Guid ItemId, string Message);
