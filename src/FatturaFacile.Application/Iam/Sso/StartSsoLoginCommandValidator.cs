// <copyright file="StartSsoLoginCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// Validates <see cref="StartSsoLoginCommand"/>.
/// </summary>
public sealed class StartSsoLoginCommandValidator : AbstractValidator<StartSsoLoginCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StartSsoLoginCommandValidator"/> class.
    /// </summary>
    public StartSsoLoginCommandValidator()
    {
        _ = RuleFor(r => r.TenantId).NotNull().OverridePropertyName("tenant_id");
    }
}
