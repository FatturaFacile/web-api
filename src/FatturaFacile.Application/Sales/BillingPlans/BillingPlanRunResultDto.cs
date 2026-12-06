// <copyright file="BillingPlanRunResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Invoices;

namespace FatturaFacile.Application.Sales.BillingPlans;

/// <summary>
/// The outcome of the billing plan run: the invoices issued and the items that were refused.
/// </summary>
/// <param name="Invoices">The issued invoices.</param>
/// <param name="Errors">The refused items.</param>
public sealed record BillingPlanRunResultDto(IReadOnlyList<InvoiceDto> Invoices, IReadOnlyList<BillingPlanRunErrorDto> Errors);
