// <copyright file="CreateFundCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Funds;

/// <summary>Validates <see cref="CreateFundCommand"/>.</summary>
public sealed class CreateFundCommandValidator : AbstractValidator<CreateFundCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateFundCommandValidator"/> class.</summary>
    public CreateFundCommandValidator()
    {
        _ = RuleFor(x => x.Code).FundCode().OverridePropertyName("code");
        _ = RuleFor(x => x.Name).FundName().OverridePropertyName("name");
        _ = RuleFor(x => x.FundType)
            .Must(v => v is not null && FundTypes.All.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected fund type is not valid.")
            .OverridePropertyName("fund_type");
        _ = RuleFor(x => x.Description).FundDescription().OverridePropertyName("description");
        _ = RuleFor(x => x.TargetAmount)
            .Must(v => v is null || FundRules.IsStorableAmount(v.Value))
            .WithMessage("The amount is not valid.")
            .OverridePropertyName("target_amount");
    }
}
