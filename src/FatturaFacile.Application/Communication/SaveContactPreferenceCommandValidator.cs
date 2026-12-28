// <copyright file="SaveContactPreferenceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FluentValidation;

namespace FatturaFacile.Application.Communication;

/// <summary>Validates <see cref="SaveContactPreferenceCommand"/>.</summary>
public sealed class SaveContactPreferenceCommandValidator : AbstractValidator<SaveContactPreferenceCommand>
{
    private const int MaxReasonLength = 255;

    /// <summary>Initializes a new instance of the <see cref="SaveContactPreferenceCommandValidator"/> class.</summary>
    public SaveContactPreferenceCommandValidator()
    {
        _ = RuleFor(c => c.Input.Channel).Must(v => CommunicationChannelCodes.All.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("channel").WithMessage("Unsupported channel.");
        _ = RuleFor(c => c.Input.IsOptedOut).NotNull().OverridePropertyName("is_opted_out").WithMessage("Say whether the contact opts out.");
        _ = RuleFor(c => c.Input.Reason).MaximumLength(MaxReasonLength).OverridePropertyName("reason").WithMessage("The reason is too long.");
    }
}
