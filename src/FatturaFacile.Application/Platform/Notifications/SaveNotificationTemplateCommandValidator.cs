// <copyright file="SaveNotificationTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Validates <see cref="SaveNotificationTemplateCommand"/>.</summary>
public sealed class SaveNotificationTemplateCommandValidator : AbstractValidator<SaveNotificationTemplateCommand>
{
    private const int MaxBodyLength = 100_000;

    /// <summary>Initializes a new instance of the <see cref="SaveNotificationTemplateCommandValidator"/> class.</summary>
    public SaveNotificationTemplateCommandValidator()
    {
        _ = RuleFor(c => c.Subject).NotEmpty().MaximumLength(255).OverridePropertyName("subject");
        _ = RuleFor(c => c.BodyHtml).NotEmpty().MaximumLength(MaxBodyLength).OverridePropertyName("body_html");
        _ = RuleFor(c => c.BodyText).MaximumLength(MaxBodyLength).OverridePropertyName("body_text");
    }
}
