// <copyright file="CreateCrmLeadWebhookCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Validates <see cref="CreateCrmLeadWebhookCommand"/>.</summary>
public sealed class CreateCrmLeadWebhookCommandValidator : AbstractValidator<CreateCrmLeadWebhookCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateCrmLeadWebhookCommandValidator"/> class.</summary>
    public CreateCrmLeadWebhookCommandValidator()
    {
        _ = RuleFor(c => c.Name).NotEmpty().MaximumLength(150).OverridePropertyName("name");
        _ = RuleFor(c => c.Provider).Must(v => CrmChoices.Allows(v, "generic", "wordpress", "webflow", "meta_ads", "linkedin")).OverridePropertyName("provider").WithMessage("The provider is not valid.");
        _ = RuleFor(c => c.DuplicateStrategy).Must(v => CrmChoices.Allows(v, "merge", "notify", "create")).OverridePropertyName("duplicate_strategy").WithMessage("The strategy is not valid.");
        _ = RuleFor(c => c.FieldMap)
            .Must(v => v is null || (v.Count <= 100 && v.All(p => p.Key.Length <= 100 && p.Value.Length <= 100)))
            .OverridePropertyName("field_map")
            .WithMessage("The field mapping is not valid.");
    }
}
