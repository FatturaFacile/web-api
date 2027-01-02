// <copyright file="SendCrmCampaignCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Crm.Campaigns;

/// <summary>Validates <see cref="SendCrmCampaignCommand"/>.</summary>
public sealed class SendCrmCampaignCommandValidator : AbstractValidator<SendCrmCampaignCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SendCrmCampaignCommandValidator"/> class.</summary>
    public SendCrmCampaignCommandValidator()
    {
        _ = RuleFor(c => c.Subject).NotEmpty().MaximumLength(200).OverridePropertyName("subject");
        _ = RuleFor(c => c.Body).NotEmpty().MaximumLength(20000).OverridePropertyName("body");
    }
}
