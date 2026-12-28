// <copyright file="AssignFeeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.FeeAssignments;

/// <summary>Validates <see cref="AssignFeeCommand"/>.</summary>
public sealed class AssignFeeCommandValidator : AbstractValidator<AssignFeeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AssignFeeCommandValidator"/> class.</summary>
    public AssignFeeCommandValidator()
    {
        _ = RuleFor(x => x.MemberId).NotNull().OverridePropertyName("member_id");
        _ = RuleFor(x => x.FeePlanId).NotNull().OverridePropertyName("fee_plan_id");
        _ = RuleFor(x => x.EndsOn)
            .Must((command, ends) => ends >= command.StartsOn)
            .When(x => x.StartsOn is not null && x.EndsOn is not null)
            .OverridePropertyName("ends_on");
    }
}
