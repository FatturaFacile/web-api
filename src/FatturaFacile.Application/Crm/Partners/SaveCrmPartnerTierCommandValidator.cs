// <copyright file="SaveCrmPartnerTierCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Validates <see cref="SaveCrmPartnerTierCommand"/>.</summary>
public sealed class SaveCrmPartnerTierCommandValidator : AbstractValidator<SaveCrmPartnerTierCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveCrmPartnerTierCommandValidator"/> class.</summary>
    public SaveCrmPartnerTierCommandValidator()
    {
        _ = RuleFor(c => c.Code).NotEmpty().When(c => c.Id is null).OverridePropertyName("code");
        _ = RuleFor(c => c.Code).MaximumLength(30).OverridePropertyName("code");
        _ = RuleFor(c => c.Name).NotEmpty().When(c => c.Id is null).OverridePropertyName("name");
        _ = RuleFor(c => c.Name).MaximumLength(100).OverridePropertyName("name");
        _ = RuleFor(c => c.Rank).NotNull().When(c => c.Id is null).OverridePropertyName("rank");
        _ = RuleFor(c => c.Rank).InclusiveBetween(0, 10000).OverridePropertyName("rank");
        _ = RuleFor(c => c.MinAnnualRevenue).InclusiveBetween(0, 9_999_999_999_999.99m).OverridePropertyName("min_annual_revenue");
        _ = RuleFor(c => c.DiscountPercent).InclusiveBetween(0, 100).OverridePropertyName("discount_percent");
        _ = RuleFor(c => c.MdfPercent).InclusiveBetween(0, 100).OverridePropertyName("mdf_percent");
    }
}
