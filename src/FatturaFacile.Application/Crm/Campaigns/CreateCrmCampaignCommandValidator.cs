// <copyright file="CreateCrmCampaignCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FluentValidation;

namespace FatturaFacile.Application.Crm.Campaigns;

/// <summary>Validates <see cref="CreateCrmCampaignCommand"/>.</summary>
public sealed class CreateCrmCampaignCommandValidator : AbstractValidator<CreateCrmCampaignCommand>
{
    private const decimal Largest = 9_999_999_999_999.99m;

    /// <summary>Initializes a new instance of the <see cref="CreateCrmCampaignCommandValidator"/> class.</summary>
    public CreateCrmCampaignCommandValidator()
    {
        _ = RuleFor(c => c.Name).NotEmpty().MaximumLength(200).OverridePropertyName("name");
        _ = RuleFor(c => c.Code).MaximumLength(50).OverridePropertyName("code");
        _ = RuleFor(c => c.Status)
            .Must(s => CrmChoices.Allows(s, [.. CrmCampaignStatuses.All]))
            .OverridePropertyName("status")
            .WithMessage("The selected status is invalid.");
        _ = RuleFor(c => c.EndDate)
            .Must((command, end) => end is null || command.StartDate is null || end >= command.StartDate)
            .OverridePropertyName("end_date")
            .WithMessage("The end cannot precede the start.");
        _ = RuleFor(c => c.BudgetedCost).InclusiveBetween(0, Largest).OverridePropertyName("budgeted_cost");
        _ = RuleFor(c => c.ActualCost).InclusiveBetween(0, Largest).OverridePropertyName("actual_cost");
        _ = RuleFor(c => c.ExpectedRevenue).InclusiveBetween(0, Largest).OverridePropertyName("expected_revenue");
        _ = RuleFor(c => c.ActualRevenue).InclusiveBetween(0, Largest).OverridePropertyName("actual_revenue");
        _ = RuleFor(c => c.UtmSource).MaximumLength(100).OverridePropertyName("utm_source");
        _ = RuleFor(c => c.UtmMedium).MaximumLength(100).OverridePropertyName("utm_medium");
        _ = RuleFor(c => c.UtmCampaign).MaximumLength(100).OverridePropertyName("utm_campaign");
    }
}
