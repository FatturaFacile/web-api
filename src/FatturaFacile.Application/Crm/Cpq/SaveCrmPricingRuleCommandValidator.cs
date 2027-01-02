// <copyright file="SaveCrmPricingRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FluentValidation;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>Validates <see cref="SaveCrmPricingRuleCommand"/>.</summary>
public sealed class SaveCrmPricingRuleCommandValidator : AbstractValidator<SaveCrmPricingRuleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveCrmPricingRuleCommandValidator"/> class.</summary>
    public SaveCrmPricingRuleCommandValidator()
    {
        _ = RuleFor(c => c.Name).NotEmpty().When(c => c.Id is null).OverridePropertyName("name");
        _ = RuleFor(c => c.Name).MaximumLength(150).OverridePropertyName("name");
        _ = RuleFor(c => c.RuleType).NotEmpty().When(c => c.Id is null).OverridePropertyName("rule_type");
        _ = RuleFor(c => c.RuleType).Must(v => CrmChoices.Allows(v, [.. CrmPricingRuleTypes.All])).OverridePropertyName("rule_type").WithMessage("The selected type is invalid.");
        _ = RuleFor(c => c.MinQuantity).NotNull().When(c => c.Id is null).OverridePropertyName("min_quantity");
        _ = RuleFor(c => c.MinQuantity).InclusiveBetween(0m, 999_999_999m).OverridePropertyName("min_quantity");
        _ = RuleFor(c => c.DiscountPercent).NotNull().When(c => c.Id is null).OverridePropertyName("discount_percent");
        _ = RuleFor(c => c.DiscountPercent).InclusiveBetween(0m, 100m).OverridePropertyName("discount_percent");
        _ = RuleFor(c => c.Priority).InclusiveBetween(1, 9999).OverridePropertyName("priority");
        _ = RuleFor(c => c.PartnerTierCode.Value).MaximumLength(40).OverridePropertyName("partner_tier_code");
    }
}
