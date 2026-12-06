// <copyright file="CompleteSamlLoginCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Saml;

/// <summary>
/// Validates <see cref="CompleteSamlLoginCommand"/>.
/// </summary>
public sealed class CompleteSamlLoginCommandValidator : AbstractValidator<CompleteSamlLoginCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CompleteSamlLoginCommandValidator"/> class.
    /// </summary>
    public CompleteSamlLoginCommandValidator()
    {
        _ = RuleFor(r => r.SamlResponse).NotEmpty().MaximumLength(2_097_152).OverridePropertyName("SAMLResponse");
        _ = RuleFor(r => r.RelayState).NotEmpty().MaximumLength(256).OverridePropertyName("RelayState");
    }
}
