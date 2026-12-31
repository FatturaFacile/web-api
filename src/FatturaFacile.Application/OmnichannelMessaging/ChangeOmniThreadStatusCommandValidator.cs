// <copyright file="ChangeOmniThreadStatusCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OmnichannelMessaging;
using FluentValidation;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Validates <see cref="ChangeOmniThreadStatusCommand"/>.</summary>
public sealed class ChangeOmniThreadStatusCommandValidator : AbstractValidator<ChangeOmniThreadStatusCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ChangeOmniThreadStatusCommandValidator"/> class.</summary>
    public ChangeOmniThreadStatusCommandValidator()
    {
        _ = RuleFor(c => c.Status)
            .NotEmpty()
            .Must(s => OmniThreadStatuses.All.Contains(s, StringComparer.Ordinal))
            .OverridePropertyName("status");
    }
}
