// <copyright file="AssignOmniThreadCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Validates <see cref="AssignOmniThreadCommand"/>.</summary>
public sealed class AssignOmniThreadCommandValidator : AbstractValidator<AssignOmniThreadCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AssignOmniThreadCommandValidator"/> class.</summary>
    public AssignOmniThreadCommandValidator()
    {
        _ = RuleFor(c => c.Input.HasUserId).Equal(toCompare: true).OverridePropertyName("user_id").WithMessage("The user id field must be present.");
    }
}
