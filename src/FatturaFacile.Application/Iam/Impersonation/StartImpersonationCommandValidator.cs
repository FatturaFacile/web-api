// <copyright file="StartImpersonationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Impersonation;

/// <summary>Validates <see cref="StartImpersonationCommand"/>.</summary>
public sealed class StartImpersonationCommandValidator : AbstractValidator<StartImpersonationCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StartImpersonationCommandValidator"/> class.
    /// </summary>
    public StartImpersonationCommandValidator()
    {
        _ = RuleFor(c => c.Input.ConsentReference).NotEmpty().MaximumLength(255).OverridePropertyName("consent_reference");
        _ = RuleFor(c => c.Input.TtlMinutes).InclusiveBetween(1, ImpersonationSessions.MaxMinutes).OverridePropertyName("ttl_minutes");
    }
}
