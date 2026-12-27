// <copyright file="UpdateGovSodRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FluentValidation;

namespace FatturaFacile.Application.Governance;

/// <summary>Validates <see cref="UpdateGovSodRuleCommand"/>.</summary>
public sealed class UpdateGovSodRuleCommandValidator : AbstractValidator<UpdateGovSodRuleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateGovSodRuleCommandValidator"/> class.</summary>
    public UpdateGovSodRuleCommandValidator()
    {
        _ = RuleFor(c => c.Input.Code).Null().OverridePropertyName("code");
        _ = RuleFor(c => c.Input.Title).NotEmpty().MaximumLength(GovRisk.TitleMaxLength).When(c => c.Input.Title is not null).OverridePropertyName("title");
        _ = RuleFor(c => c.Input.Description).MaximumLength(GovRisk.TextMaxLength).OverridePropertyName("description");
        _ = RuleFor(c => c.Input.DutiesA).Must(v => v is null || (v.Count > 0 && v.Count <= GovSodRule.MaxDutiesPerGroup && v.All(GovSodRuleFormats.IsDuty)))
            .WithMessage("Give 1 to 20 duties such as module.access.").When(c => c.Input.DutiesA is not null).OverridePropertyName("duties_a");
        _ = RuleFor(c => c.Input.DutiesB).Must(v => v is null || (v.Count > 0 && v.Count <= GovSodRule.MaxDutiesPerGroup && v.All(GovSodRuleFormats.IsDuty)))
            .WithMessage("Give 1 to 20 duties such as module.access.").When(c => c.Input.DutiesB is not null).OverridePropertyName("duties_b");
        _ = RuleFor(c => c.Input.Severity).Must(v => v is null || GovSodSeverities.All.Contains(v, StringComparer.Ordinal))
            .WithMessage("Unsupported severity.").OverridePropertyName("severity");
    }
}
