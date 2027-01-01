// <copyright file="SaveCrmLeadSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Validates <see cref="SaveCrmLeadSettingsCommand"/>.</summary>
public sealed class SaveCrmLeadSettingsCommandValidator : AbstractValidator<SaveCrmLeadSettingsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveCrmLeadSettingsCommandValidator"/> class.</summary>
    public SaveCrmLeadSettingsCommandValidator()
    {
        _ = RuleFor(c => c.WarmThreshold).InclusiveBetween(0, 100).OverridePropertyName("warm_threshold");
        _ = RuleFor(c => c.HotThreshold).InclusiveBetween(0, 100).OverridePropertyName("hot_threshold");
        _ = RuleFor(c => c.AutoQualifyThreshold).InclusiveBetween(0, 101).OverridePropertyName("auto_qualify_threshold");
        _ = RuleFor(c => c.DedupMode).Must(v => CrmChoices.Allows(v, "auto_merge", "notify")).OverridePropertyName("dedup_mode").WithMessage("The mode is not valid.");
        _ = RuleFor(c => c.DedupLevenshteinMax).InclusiveBetween(0, 10).OverridePropertyName("dedup_levenshtein_max");
        _ = RuleFor(c => c.DedupSimilarityMin).InclusiveBetween(0.5m, 1m).OverridePropertyName("dedup_similarity_min");
        _ = RuleFor(c => c.DefaultCountry).Must(v => v is null || (v.Length == 2 && v.All(char.IsAsciiLetter))).OverridePropertyName("default_country").WithMessage("Use the two letters of the country.");
    }
}
