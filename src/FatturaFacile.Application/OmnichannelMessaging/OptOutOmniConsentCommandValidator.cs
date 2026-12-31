// <copyright file="OptOutOmniConsentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Validates <see cref="OptOutOmniConsentCommand"/>.</summary>
public sealed class OptOutOmniConsentCommandValidator : AbstractValidator<OptOutOmniConsentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="OptOutOmniConsentCommandValidator"/> class.</summary>
    public OptOutOmniConsentCommandValidator()
    {
        _ = RuleFor(c => c.Reason).MaximumLength(255).OverridePropertyName("reason");
    }
}
