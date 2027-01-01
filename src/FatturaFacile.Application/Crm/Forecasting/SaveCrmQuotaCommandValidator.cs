// <copyright file="SaveCrmQuotaCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Crm.Forecasting;

/// <summary>Validates <see cref="SaveCrmQuotaCommand"/>.</summary>
public sealed class SaveCrmQuotaCommandValidator : AbstractValidator<SaveCrmQuotaCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveCrmQuotaCommandValidator"/> class.</summary>
    public SaveCrmQuotaCommandValidator()
    {
        _ = RuleFor(c => c.UserId).NotEmpty().When(c => c.Id is null).OverridePropertyName("user_id");
        _ = RuleFor(c => c.PeriodStart).NotNull().When(c => c.Id is null).OverridePropertyName("period_start");
        _ = RuleFor(c => c.PeriodEnd).NotNull().When(c => c.Id is null).OverridePropertyName("period_end");
        _ = RuleFor(c => c.TargetAmount).NotNull().When(c => c.Id is null).OverridePropertyName("target_amount");
        _ = RuleFor(c => c.TargetAmount).GreaterThan(0m).LessThanOrEqualTo(9_999_999_999_999m).OverridePropertyName("target_amount");
        _ = RuleFor(c => c.Currency).Length(3).OverridePropertyName("currency");
        _ = RuleFor(c => c.Notes.Value).MaximumLength(2000).OverridePropertyName("notes");
    }
}
