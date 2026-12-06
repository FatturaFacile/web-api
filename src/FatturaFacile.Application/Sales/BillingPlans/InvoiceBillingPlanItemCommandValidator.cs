// <copyright file="InvoiceBillingPlanItemCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Invoices;
using FluentValidation;

namespace FatturaFacile.Application.Sales.BillingPlans;

/// <summary>
/// Validates <see cref="InvoiceBillingPlanItemCommand"/>: the overrides.
/// </summary>
public sealed class InvoiceBillingPlanItemCommandValidator : AbstractValidator<InvoiceBillingPlanItemCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="InvoiceBillingPlanItemCommandValidator"/> class.
    /// </summary>
    public InvoiceBillingPlanItemCommandValidator()
    {
        this.AddOverrideRules(c => c.Overrides);
    }
}
