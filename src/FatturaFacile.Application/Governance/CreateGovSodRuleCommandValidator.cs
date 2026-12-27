// <copyright file="CreateGovSodRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FluentValidation;

namespace FatturaFacile.Application.Governance;

/// <summary>Validates <see cref="CreateGovSodRuleCommand"/>.</summary>
public sealed class CreateGovSodRuleCommandValidator : AbstractValidator<CreateGovSodRuleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateGovSodRuleCommandValidator"/> class.</summary>
    public CreateGovSodRuleCommandValidator()
    {
        _ = RuleFor(c => c.Input.Code).NotEmpty().MaximumLength(GovSodRule.CodeMaxLength).Matches(GovSodRuleFormats.Code).OverridePropertyName("code");
        _ = RuleFor(c => c.Input.Title).NotEmpty().MaximumLength(GovRisk.TitleMaxLength).OverridePropertyName("title");
        _ = RuleFor(c => c.Input.Description).MaximumLength(GovRisk.TextMaxLength).OverridePropertyName("description");
        _ = RuleFor(c => c.Input.DutiesA).NotNull().Must(v => v is null || (v.Count > 0 && v.Count <= GovSodRule.MaxDutiesPerGroup && v.All(GovSodRuleFormats.IsDuty)))
            .WithMessage("Give 1 to 20 duties such as module.access.").OverridePropertyName("duties_a");
        _ = RuleFor(c => c.Input.DutiesB).NotNull().Must(v => v is null || (v.Count > 0 && v.Count <= GovSodRule.MaxDutiesPerGroup && v.All(GovSodRuleFormats.IsDuty)))
            .WithMessage("Give 1 to 20 duties such as module.access.").OverridePropertyName("duties_b");
        _ = RuleFor(c => c.Input.Severity).Must(v => v is null || GovSodSeverities.All.Contains(v, StringComparer.Ordinal))
            .WithMessage("Unsupported severity.").OverridePropertyName("severity");
    }
}
