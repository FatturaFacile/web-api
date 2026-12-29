// <copyright file="RegisterBadgeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Credentials;

/// <summary>Validates <see cref="RegisterBadgeCommand"/>.</summary>
public sealed class RegisterBadgeCommandValidator : AbstractValidator<RegisterBadgeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RegisterBadgeCommandValidator"/> class.</summary>
    /// <param name="timeProvider">The clock.</param>
    public RegisterBadgeCommandValidator(TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);
        _ = RuleFor(x => x.Uid).NotEmpty().MinimumLength(4).MaximumLength(128).OverridePropertyName("uid");
        _ = RuleFor(x => x.ExpiresAt)
            .Must(value => value is null || value > timeProvider.GetUtcNow())
            .WithMessage("The date must be in the future.")
            .OverridePropertyName("expires_at");
    }
}
