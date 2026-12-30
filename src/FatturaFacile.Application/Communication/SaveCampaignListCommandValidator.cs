// <copyright file="SaveCampaignListCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Communication;

/// <summary>Validates <see cref="SaveCampaignListCommand"/>.</summary>
public sealed class SaveCampaignListCommandValidator : AbstractValidator<SaveCampaignListCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveCampaignListCommandValidator"/> class.</summary>
    public SaveCampaignListCommandValidator()
    {
        _ = RuleFor(c => c.Input).SetValidator(new CampaignListInputValidator()).OverridePropertyName(string.Empty);
    }
}
