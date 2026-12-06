// <copyright file="VerifyDsarIdentityCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// Validates <see cref="VerifyDsarIdentityCommand"/> with the rules of Laravel "VerifyDsarIdentityRequest".
/// </summary>
public sealed class VerifyDsarIdentityCommandValidator : AbstractValidator<VerifyDsarIdentityCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="VerifyDsarIdentityCommandValidator"/> class.
    /// </summary>
    public VerifyDsarIdentityCommandValidator()
    {
        _ = RuleFor(c => c.Method)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The method field is required.")
            .MaximumLength(80)
            .WithMessage("The method field must not be greater than 80 characters.")
            .OverridePropertyName("method");
    }
}
