// <copyright file="SimulateArubaNotificationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;
using FluentValidation;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Validates <see cref="SimulateArubaNotificationCommand"/>.</summary>
public sealed class SimulateArubaNotificationCommandValidator : AbstractValidator<SimulateArubaNotificationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SimulateArubaNotificationCommandValidator"/> class.</summary>
    public SimulateArubaNotificationCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.TransmissionId is null)
            {
                context.AddFailure("transmission_id", "The transmission id field is required.");
            }

            if (command.NotificationType is null)
            {
                context.AddFailure("notification_type", "The notification type field is required.");
            }
            else if (!ArubaNotificationTypes.Simulable.Contains(command.NotificationType, StringComparer.Ordinal))
            {
                context.AddFailure("notification_type", "The selected notification type is invalid.");
            }
        });
    }
}
