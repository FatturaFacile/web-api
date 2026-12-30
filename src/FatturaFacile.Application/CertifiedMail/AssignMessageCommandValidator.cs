// <copyright file="AssignMessageCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Validates <see cref="AssignMessageCommand"/>.</summary>
public sealed class AssignMessageCommandValidator : AbstractValidator<AssignMessageCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AssignMessageCommandValidator"/> class.</summary>
    public AssignMessageCommandValidator()
    {
        _ = RuleFor(c => c.UserId).NotNull().OverridePropertyName("user_id").When(c => string.IsNullOrWhiteSpace(c.Role));
        _ = RuleFor(c => c.Role).NotEmpty().OverridePropertyName("role").When(c => c.UserId is null);
        _ = RuleFor(c => c.Role).MaximumLength(40).OverridePropertyName("role");
    }
}
