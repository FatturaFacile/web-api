// <copyright file="ConfigureGovSodDocumentRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FluentValidation;

namespace FatturaFacile.Application.Governance;

/// <summary>Validates <see cref="ConfigureGovSodDocumentRuleCommand"/>.</summary>
public sealed class ConfigureGovSodDocumentRuleCommandValidator : AbstractValidator<ConfigureGovSodDocumentRuleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ConfigureGovSodDocumentRuleCommandValidator"/> class.</summary>
    public ConfigureGovSodDocumentRuleCommandValidator()
    {
        _ = RuleFor(c => c.Input.Severity).Must(v => v is not null && GovSodSeverities.All.Contains(v, StringComparer.Ordinal))
            .WithMessage("Unsupported severity.").OverridePropertyName("severity");
        _ = RuleFor(c => c.Input.IsActive).NotNull().OverridePropertyName("is_active");
    }
}
