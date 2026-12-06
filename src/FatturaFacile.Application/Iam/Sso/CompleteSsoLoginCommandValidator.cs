// <copyright file="CompleteSsoLoginCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// Validates <see cref="CompleteSsoLoginCommand"/>.
/// </summary>
public sealed class CompleteSsoLoginCommandValidator : AbstractValidator<CompleteSsoLoginCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CompleteSsoLoginCommandValidator"/> class.
    /// </summary>
    public CompleteSsoLoginCommandValidator()
    {
        _ = RuleFor(r => r.Code).NotEmpty().MaximumLength(2048).OverridePropertyName("code");
        _ = RuleFor(r => r.State).NotEmpty().MaximumLength(256).OverridePropertyName("state");
    }
}
