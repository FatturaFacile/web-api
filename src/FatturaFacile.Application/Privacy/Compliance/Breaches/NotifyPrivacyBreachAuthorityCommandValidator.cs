// <copyright file="NotifyPrivacyBreachAuthorityCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;
using FluentValidation;

namespace FatturaFacile.Application.Privacy.Compliance.Breaches;

/// <summary>
/// Validates <see cref="NotifyPrivacyBreachAuthorityCommand"/>.
/// </summary>
public sealed class NotifyPrivacyBreachAuthorityCommandValidator : AbstractValidator<NotifyPrivacyBreachAuthorityCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="NotifyPrivacyBreachAuthorityCommandValidator"/> class.
    /// </summary>
    public NotifyPrivacyBreachAuthorityCommandValidator()
    {
        _ = RuleFor(c => c.Regulation).RequiredOneOf("regulation", PrivacyRegulations.Notification);
        _ = RuleFor(c => c.DelayReason).OptionalText("delay_reason", PrivacyDataBreach.NoteMaxLength);
    }
}
