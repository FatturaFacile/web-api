// <copyright file="AddCrmCampaignMembersCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Crm.Campaigns;

/// <summary>Validates <see cref="AddCrmCampaignMembersCommand"/>.</summary>
public sealed class AddCrmCampaignMembersCommandValidator : AbstractValidator<AddCrmCampaignMembersCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AddCrmCampaignMembersCommandValidator"/> class.</summary>
    public AddCrmCampaignMembersCommandValidator()
    {
        _ = RuleFor(c => c.ContactId)
            .Must((command, _) => Given(command) == 1)
            .OverridePropertyName("contact_id")
            .WithMessage("Give exactly one contact, lead or segment.");
    }

    private static int Given(AddCrmCampaignMembersCommand command) =>
        (command.ContactId is null ? 0 : 1) + (command.LeadId is null ? 0 : 1) + (command.SegmentId is null ? 0 : 1);
}
