// <copyright file="UpdatePrivacySettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;
using FluentValidation;

namespace FatturaFacile.Application.Privacy.Compliance.Deadlines;

/// <summary>
/// Validates <see cref="UpdatePrivacySettingsCommand"/>.
/// </summary>
public sealed class UpdatePrivacySettingsCommandValidator : AbstractValidator<UpdatePrivacySettingsCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdatePrivacySettingsCommandValidator"/> class.
    /// </summary>
    public UpdatePrivacySettingsCommandValidator()
    {
        _ = RuleFor(c => c.DsrDeadlineDays).RequiredBetween("dsr_deadline_days", PrivacyDeadlines.MinDeadlineDays, PrivacyDeadlines.MaxDeadlineDays);
    }
}
