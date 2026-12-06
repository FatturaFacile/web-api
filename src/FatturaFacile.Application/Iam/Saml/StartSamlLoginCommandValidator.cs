// <copyright file="StartSamlLoginCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Saml;

/// <summary>
/// Validates <see cref="StartSamlLoginCommand"/>.
/// </summary>
public sealed class StartSamlLoginCommandValidator : AbstractValidator<StartSamlLoginCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StartSamlLoginCommandValidator"/> class.
    /// </summary>
    public StartSamlLoginCommandValidator()
    {
        _ = RuleFor(r => r.TenantId).NotNull().OverridePropertyName("tenant_id");
    }
}
