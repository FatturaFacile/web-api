// <copyright file="CreateFeeCampaignCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>Validates <see cref="CreateFeeCampaignCommand"/>.</summary>
public sealed class CreateFeeCampaignCommandValidator : AbstractValidator<CreateFeeCampaignCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateFeeCampaignCommandValidator"/> class.</summary>
    public CreateFeeCampaignCommandValidator()
    {
        _ = RuleFor(x => x.FiscalYear).NotNull().InclusiveBetween(2000, 2100).OverridePropertyName("fiscal_year");
        _ = RuleFor(x => x.CampaignName).NotEmpty().MaximumLength(255).OverridePropertyName("campaign_name");
        _ = RuleFor(x => x.BillingDate).NotNull().OverridePropertyName("billing_date");
        _ = RuleFor(x => x.DueDate)
            .NotNull()
            .Must((command, due) => due is null || command.BillingDate is null || due >= command.BillingDate)
            .WithMessage("The due date cannot be before the billing date.")
            .Must(due => due is null || (due.Value.Year >= 2000 && due.Value.Year <= 2101))
            .WithMessage("The due date is out of range.")
            .OverridePropertyName("due_date");
        _ = RuleFor(x => x.PaymentChannel)
            .Must(v => v is null || FeeCampaignChannels.All.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected payment channel is not valid.")
            .OverridePropertyName("payment_channel");
        _ = RuleFor(x => x.MembershipTypeIds)
            .Must(v => v is null || v.Count <= 100)
            .WithMessage("At most 100 membership types.")
            .OverridePropertyName("membership_type_ids");
    }
}
