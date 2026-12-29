// <copyright file="UpdateFundCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Funds;

/// <summary>Validates <see cref="UpdateFundCommand"/>.</summary>
public sealed class UpdateFundCommandValidator : AbstractValidator<UpdateFundCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateFundCommandValidator"/> class.</summary>
    public UpdateFundCommandValidator()
    {
        _ = RuleFor(x => x.Code.Value).FundCode().When(x => x.Code.HasValue).OverridePropertyName("code");
        _ = RuleFor(x => x.Name.Value).FundName().When(x => x.Name.HasValue).OverridePropertyName("name");
        _ = RuleFor(x => x.FundType.Value)
            .Must(v => v is not null && FundTypes.All.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected fund type is not valid.")
            .When(x => x.FundType.HasValue)
            .OverridePropertyName("fund_type");
        _ = RuleFor(x => x.Description.Value).FundDescription().When(x => x.Description.HasValue).OverridePropertyName("description");
        _ = RuleFor(x => x.TargetAmount.Value)
            .Must(v => v is null || FundRules.IsStorableAmount(v.Value))
            .WithMessage("The amount is not valid.")
            .When(x => x.TargetAmount.HasValue)
            .OverridePropertyName("target_amount");
    }
}
