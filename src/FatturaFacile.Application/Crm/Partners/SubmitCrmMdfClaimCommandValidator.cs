// <copyright file="SubmitCrmMdfClaimCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Validates <see cref="SubmitCrmMdfClaimCommand"/>.</summary>
public sealed class SubmitCrmMdfClaimCommandValidator : AbstractValidator<SubmitCrmMdfClaimCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SubmitCrmMdfClaimCommandValidator"/> class.</summary>
    public SubmitCrmMdfClaimCommandValidator()
    {
        _ = RuleFor(c => c.Activity).NotEmpty().MaximumLength(190).OverridePropertyName("activity");
        _ = RuleFor(c => c.Amount).NotNull().GreaterThan(0).LessThanOrEqualTo(9_999_999_999_999.99m).OverridePropertyName("amount");
    }
}
