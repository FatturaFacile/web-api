// <copyright file="GrantGovSodExceptionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FluentValidation;

namespace FatturaFacile.Application.Governance;

/// <summary>Validates <see cref="GrantGovSodExceptionCommand"/>.</summary>
public sealed class GrantGovSodExceptionCommandValidator : AbstractValidator<GrantGovSodExceptionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="GrantGovSodExceptionCommandValidator"/> class.</summary>
    public GrantGovSodExceptionCommandValidator()
    {
        _ = RuleFor(c => c.Input.RuleId).NotNull().OverridePropertyName("rule_id");
        _ = RuleFor(c => c.Input.UserId).NotNull().OverridePropertyName("user_id");
        _ = RuleFor(c => c.Input.Justification).NotEmpty().MinimumLength(10).MaximumLength(GovRisk.TextMaxLength).OverridePropertyName("justification");
        _ = RuleFor(c => c.Input.ExpiresAt).NotNull().OverridePropertyName("expires_at");
    }
}
