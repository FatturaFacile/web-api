// <copyright file="RecordSdiNotificationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sdi;
using FluentValidation;

namespace FatturaFacile.Application.Esterometro;

/// <summary>The rules of <see cref="RecordSdiNotificationCommand"/> (Laravel "RecordSdiNotificationRequest").</summary>
public sealed class RecordSdiNotificationCommandValidator : AbstractValidator<RecordSdiNotificationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordSdiNotificationCommandValidator"/> class.</summary>
    public RecordSdiNotificationCommandValidator()
    {
        _ = RuleFor(c => c.NotificationType).NotEmpty().WithMessage("The notification type field is required.").OverridePropertyName("notification_type");
        _ = RuleFor(c => c.NotificationType)
            .Must(t => SdiNotificationTypes.All.Contains(t, StringComparer.Ordinal)).When(c => !string.IsNullOrEmpty(c.NotificationType))
            .WithMessage("The selected notification type is invalid.")
            .OverridePropertyName("notification_type");
        _ = RuleFor(c => c.SdiIdentificativo).MaximumLength(64).WithMessage("The sdi identificativo field must not be greater than 64 characters.").OverridePropertyName("sdi_identificativo");
        _ = RuleFor(c => c.ErrorCode).MaximumLength(30).WithMessage("The error code field must not be greater than 30 characters.").OverridePropertyName("error_code");
        _ = RuleFor(c => c.ErrorDescription).MaximumLength(2000).WithMessage("The error description field must not be greater than 2000 characters.").OverridePropertyName("error_description");
    }
}
