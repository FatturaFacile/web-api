// <copyright file="PreviewProRataSplitQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TaxEngine;
using FluentValidation;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Validates <see cref="PreviewProRataSplitQuery"/>.</summary>
public sealed class PreviewProRataSplitQueryValidator : AbstractValidator<PreviewProRataSplitQuery>
{
    /// <summary>Initializes a new instance of the <see cref="PreviewProRataSplitQueryValidator"/> class.</summary>
    public PreviewProRataSplitQueryValidator()
    {
        _ = RuleFor(q => q.VatCode).NotEmpty().MaximumLength(40);
        _ = RuleFor(q => q.ServicePeriodStartDate).NotNull();
        _ = RuleFor(q => q.ServicePeriodEndDate)
            .NotNull()
            .Must((q, end) => end >= q.ServicePeriodStartDate)
            .When(q => q.ServicePeriodStartDate is not null, ApplyConditionTo.CurrentValidator)
            .WithMessage("The service period end date must be a date after or equal to the start date.");

        // The split walks the period interval by interval, so the period is bounded.
        _ = RuleFor(q => q.ServicePeriodEndDate)
            .Must((q, end) => end!.Value.DayNumber - q.ServicePeriodStartDate!.Value.DayNumber <= 36_525)
            .When(q => q.ServicePeriodStartDate is not null && q.ServicePeriodEndDate is not null)
            .WithMessage("The service period cannot be longer than 100 years.");
        _ = RuleFor(q => q.NetAmount).NotNull().InclusiveBetween(0m, 999_999_999_999m);
        _ = RuleFor(q => q.Currency).NotEmpty().Matches("^[A-Za-z]{3}$");
        _ = RuleFor(q => q.AllocationMethod)
            .Must(v => TaxAllocationMethods.All.Contains(v, StringComparer.Ordinal))
            .When(q => !string.IsNullOrEmpty(q.AllocationMethod))
            .WithMessage("The selected allocation method is invalid.");
    }
}
