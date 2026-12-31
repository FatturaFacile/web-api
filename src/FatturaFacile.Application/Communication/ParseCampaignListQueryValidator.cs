// <copyright file="ParseCampaignListQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Communication;

/// <summary>Validates <see cref="ParseCampaignListQuery"/>.</summary>
public sealed class ParseCampaignListQueryValidator : AbstractValidator<ParseCampaignListQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ParseCampaignListQueryValidator"/> class.</summary>
    public ParseCampaignListQueryValidator()
    {
        _ = RuleFor(q => q.Input).SetValidator(new CampaignListInputValidator()).OverridePropertyName(string.Empty);
    }
}
