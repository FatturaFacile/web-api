// <copyright file="RunBillingPlansCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.BillingPlans;

/// <summary>
/// Validates <see cref="RunBillingPlansCommand"/>.
/// </summary>
public sealed class RunBillingPlansCommandValidator : AbstractValidator<RunBillingPlansCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RunBillingPlansCommandValidator"/> class.
    /// </summary>
    public RunBillingPlansCommandValidator()
    {
        _ = RuleFor(c => c.UpToDate.Value)
            .NotNull()
            .WithMessage("The up to date field is required.")
            .OverridePropertyName("up_to_date");
    }
}
