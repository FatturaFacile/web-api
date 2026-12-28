// <copyright file="MarkNotificationsReadCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>The rules of <see cref="MarkNotificationsReadCommand"/>.</summary>
public sealed class MarkNotificationsReadCommandValidator : AbstractValidator<MarkNotificationsReadCommand>
{
    /// <summary>Initializes a new instance of the <see cref="MarkNotificationsReadCommandValidator"/> class.</summary>
    public MarkNotificationsReadCommandValidator()
    {
        _ = RuleFor(c => c.Ids).NotEmpty().Must(ids => ids is null || ids.Count <= 500).WithMessage("At most 500 notifications can be marked at once.").OverridePropertyName("ids");
    }
}
