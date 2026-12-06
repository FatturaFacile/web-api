// <copyright file="RejectPrivacyRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;
using FluentValidation;

namespace FatturaFacile.Application.Privacy.Compliance.Requests;

/// <summary>
/// Validates <see cref="RejectPrivacyRequestCommand"/>.
/// </summary>
public sealed class RejectPrivacyRequestCommandValidator : AbstractValidator<RejectPrivacyRequestCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RejectPrivacyRequestCommandValidator"/> class.
    /// </summary>
    public RejectPrivacyRequestCommandValidator()
    {
        _ = RuleFor(c => c.Reason).RequiredText("reason", PrivacyDataSubjectRequest.NoteMaxLength);
    }
}
