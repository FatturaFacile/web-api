// <copyright file="TestNotificationTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Validates <see cref="TestNotificationTemplateCommand"/>.</summary>
public sealed class TestNotificationTemplateCommandValidator : AbstractValidator<TestNotificationTemplateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="TestNotificationTemplateCommandValidator"/> class.</summary>
    public TestNotificationTemplateCommandValidator()
    {
        _ = RuleFor(c => c.Email).EmailAddress().MaximumLength(160).OverridePropertyName("email");
    }
}
