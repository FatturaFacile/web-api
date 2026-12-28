// <copyright file="RegisterNotificationDeviceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Validates <see cref="RegisterNotificationDeviceCommand"/>.</summary>
public sealed class RegisterNotificationDeviceCommandValidator : AbstractValidator<RegisterNotificationDeviceCommand>
{
    private static readonly string[] Platforms = ["ios", "android", "web"];

    /// <summary>Initializes a new instance of the <see cref="RegisterNotificationDeviceCommandValidator"/> class.</summary>
    public RegisterNotificationDeviceCommandValidator()
    {
        _ = RuleFor(c => c.Platform).NotEmpty().Must(p => Platforms.Contains(p, StringComparer.Ordinal)).OverridePropertyName("platform");
        _ = RuleFor(c => c.Token).NotEmpty().MaximumLength(500).OverridePropertyName("token");
        _ = RuleFor(c => c.Name).MaximumLength(120).OverridePropertyName("name");
    }
}
