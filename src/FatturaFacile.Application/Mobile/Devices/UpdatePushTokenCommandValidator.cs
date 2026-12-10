// <copyright file="UpdatePushTokenCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Mobile;
using FluentValidation;

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// Validates <see cref="UpdatePushTokenCommand"/>.
/// </summary>
public sealed class UpdatePushTokenCommandValidator : AbstractValidator<UpdatePushTokenCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdatePushTokenCommandValidator"/> class.</summary>
    public UpdatePushTokenCommandValidator()
    {
        _ = RuleFor(c => c.PushToken)
            .NotEmpty()
            .WithMessage("The push token field is required.")
            .OverridePropertyName("push_token");
        _ = RuleFor(c => c.PushProvider)
            .Must(value => PushProviders.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected push provider is invalid.")
            .When(c => c.PushProvider is not null)
            .OverridePropertyName("push_provider");
        _ = RuleFor(c => c.AppVersion)
            .MaximumLength(MobileDeviceSession.AppVersionMaxLength)
            .WithMessage("The app version field must not be greater than 30 characters.")
            .OverridePropertyName("app_version");
    }
}
