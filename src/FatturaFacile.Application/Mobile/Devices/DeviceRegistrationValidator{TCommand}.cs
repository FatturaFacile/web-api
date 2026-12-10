// <copyright file="DeviceRegistrationValidator{TCommand}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Mobile;
using FluentValidation;

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// The rules of the fields of a device registration (Laravel inline validation of "MobileDeviceController@register").
/// </summary>
/// <typeparam name="TCommand">The command that carries the fields.</typeparam>
public abstract class DeviceRegistrationValidator<TCommand> : AbstractValidator<TCommand>
    where TCommand : IDeviceRegistration
{
    /// <summary>Initializes a new instance of the <see cref="DeviceRegistrationValidator{TCommand}"/> class.</summary>
    protected DeviceRegistrationValidator()
    {
        _ = RuleFor(c => c.DeviceId)
            .NotEmpty()
            .WithMessage("The device id field is required.")
            .OverridePropertyName("device_id");
        _ = RuleFor(c => c.DeviceId)
            .MaximumLength(MobileDeviceSession.DeviceTextMaxLength)
            .WithMessage("The device id field must not be greater than 191 characters.")
            .OverridePropertyName("device_id");
        _ = RuleFor(c => c.DeviceName)
            .MaximumLength(MobileDeviceSession.DeviceTextMaxLength)
            .WithMessage("The device name field must not be greater than 191 characters.")
            .OverridePropertyName("device_name");
        _ = RuleFor(c => c.Platform)
            .NotEmpty()
            .WithMessage("The platform field is required.");
        _ = RuleFor(c => c.Platform)
            .Must(value => MobilePlatforms.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected platform is invalid.")
            .When(c => !string.IsNullOrEmpty(c.Platform));
        _ = RuleFor(c => c.AppVersion)
            .MaximumLength(MobileDeviceSession.AppVersionMaxLength)
            .WithMessage("The app version field must not be greater than 30 characters.")
            .OverridePropertyName("app_version");
        _ = RuleFor(c => c.PushProvider)
            .Must(value => PushProviders.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected push provider is invalid.")
            .When(c => c.PushProvider is not null)
            .OverridePropertyName("push_provider");
    }
}
