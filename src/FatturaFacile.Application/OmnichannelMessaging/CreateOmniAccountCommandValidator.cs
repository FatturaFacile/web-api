// <copyright file="CreateOmniAccountCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OmnichannelMessaging;
using FluentValidation;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Validates <see cref="CreateOmniAccountCommand"/>.</summary>
public sealed class CreateOmniAccountCommandValidator : OmniAccountValidator<CreateOmniAccountCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateOmniAccountCommandValidator"/> class.</summary>
    public CreateOmniAccountCommandValidator()
        : base(c => c.Input)
    {
        _ = RuleFor(c => c.Input.ChannelType)
            .Must(t => t is not null && OmniChannelTypes.All.Contains(t, StringComparer.Ordinal))
            .OverridePropertyName("channel_type")
            .WithMessage("Unknown channel type.");
        _ = RuleFor(c => c.Input.DisplayName).NotEmpty().MaximumLength(160).OverridePropertyName("display_name");
    }
}
