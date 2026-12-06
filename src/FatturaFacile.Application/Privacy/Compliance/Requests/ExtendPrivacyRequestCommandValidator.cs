// <copyright file="ExtendPrivacyRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;
using FluentValidation;

namespace FatturaFacile.Application.Privacy.Compliance.Requests;

/// <summary>
/// Validates <see cref="ExtendPrivacyRequestCommand"/>.
/// </summary>
public sealed class ExtendPrivacyRequestCommandValidator : AbstractValidator<ExtendPrivacyRequestCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExtendPrivacyRequestCommandValidator"/> class.
    /// </summary>
    public ExtendPrivacyRequestCommandValidator()
    {
        _ = RuleFor(c => c.Days).RequiredBetween("days", 1, PrivacyDeadlines.MaxExtensionDays);
        _ = RuleFor(c => c.Reason).RequiredText("reason", PrivacyDataSubjectRequest.NoteMaxLength);
    }
}
