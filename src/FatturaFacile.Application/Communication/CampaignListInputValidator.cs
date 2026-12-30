// <copyright file="CampaignListInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Communication;

/// <summary>The rules of a sent recipient list.</summary>
public sealed class CampaignListInputValidator : AbstractValidator<CampaignListInput>
{
    /// <summary>Initializes a new instance of the <see cref="CampaignListInputValidator"/> class.</summary>
    public CampaignListInputValidator()
    {
        _ = RuleFor(i => i.Text)
            .Must(v => !string.IsNullOrWhiteSpace(v) && v.Length <= CampaignListLimits.MaxTextLength)
            .OverridePropertyName("text").WithMessage("Enter a list of at most 500000 characters.");
        _ = RuleFor(i => i.EmailColumn).MaximumLength(CampaignListLimits.MaxNameLength).OverridePropertyName("email_column");
    }
}
