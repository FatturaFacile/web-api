// <copyright file="MarkPrivacyBreachNotificationNotRequiredCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;
using FluentValidation;

namespace FatturaFacile.Application.Privacy.Compliance.Breaches;

/// <summary>
/// Validates <see cref="MarkPrivacyBreachNotificationNotRequiredCommand"/>.
/// </summary>
public sealed class MarkPrivacyBreachNotificationNotRequiredCommandValidator : AbstractValidator<MarkPrivacyBreachNotificationNotRequiredCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MarkPrivacyBreachNotificationNotRequiredCommandValidator"/> class.
    /// </summary>
    public MarkPrivacyBreachNotificationNotRequiredCommandValidator()
    {
        _ = RuleFor(c => c.Reason).RequiredText("reason", PrivacyDataBreach.NoteMaxLength);
    }
}
