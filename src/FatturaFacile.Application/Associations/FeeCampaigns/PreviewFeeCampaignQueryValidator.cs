// <copyright file="PreviewFeeCampaignQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>Validates <see cref="PreviewFeeCampaignQuery"/>.</summary>
public sealed class PreviewFeeCampaignQueryValidator : AbstractValidator<PreviewFeeCampaignQuery>
{
    /// <summary>Initializes a new instance of the <see cref="PreviewFeeCampaignQueryValidator"/> class.</summary>
    public PreviewFeeCampaignQueryValidator()
    {
        _ = RuleFor(x => x.FiscalYear).NotNull().InclusiveBetween(2000, 2100).OverridePropertyName("fiscal_year");
        _ = RuleFor(x => x.DueDate)
            .NotNull()
            .Must(v => v is null || (v.Value.Year >= 2000 && v.Value.Year <= 2101))
            .WithMessage("The due date is out of range.")
            .OverridePropertyName("due_date");
        _ = RuleFor(x => x.MembershipTypeIds)
            .Must(v => v is null || v.Count <= 100)
            .WithMessage("At most 100 membership types.")
            .OverridePropertyName("membership_type_ids");
    }
}
