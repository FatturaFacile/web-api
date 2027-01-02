// <copyright file="SelfBillingRunInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>The shape of a run.</summary>
public sealed class SelfBillingRunInputValidator : AbstractValidator<SelfBillingRunInput>
{
    /// <summary>Initializes a new instance of the <see cref="SelfBillingRunInputValidator"/> class.</summary>
    public SelfBillingRunInputValidator()
    {
        _ = RuleFor(i => i.AgreementId).NotNull();
        _ = RuleFor(i => i.PeriodFrom).NotNull();
        _ = RuleFor(i => i.PeriodTo).NotNull().GreaterThanOrEqualTo(i => i.PeriodFrom).When(i => i.PeriodFrom is not null, ApplyConditionTo.CurrentValidator);
        _ = RuleFor(i => i.SourceIds)
            .Must(ids => ids is null || (ids.Count is > 0 and <= 500 && ids.ToHashSet().Count == ids.Count))
            .WithMessage("Choose between 1 and 500 sources, each once.");
    }
}
