// <copyright file="ListBillingPlansQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.BillingPlans;

/// <summary>
/// Validates <see cref="ListBillingPlansQuery"/>: the status must be one of the plan statuses.
/// </summary>
public sealed class ListBillingPlansQueryValidator : AbstractValidator<ListBillingPlansQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListBillingPlansQueryValidator"/> class.
    /// </summary>
    public ListBillingPlansQueryValidator()
    {
        _ = RuleFor(q => q.Status)
            .Must(status => BillingPlanStatuses.All.Contains(status!.Trim(), StringComparer.Ordinal))
            .WithMessage("The selected status is invalid.")
            .When(q => !string.IsNullOrWhiteSpace(q.Status))
            .OverridePropertyName("status");
    }
}
