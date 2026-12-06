// <copyright file="VerifyPrivacyRequestIdentityCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;
using FluentValidation;

namespace FatturaFacile.Application.Privacy.Compliance.Requests;

/// <summary>
/// Validates <see cref="VerifyPrivacyRequestIdentityCommand"/>.
/// </summary>
public sealed class VerifyPrivacyRequestIdentityCommandValidator : AbstractValidator<VerifyPrivacyRequestIdentityCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="VerifyPrivacyRequestIdentityCommandValidator"/> class.
    /// </summary>
    public VerifyPrivacyRequestIdentityCommandValidator()
    {
        _ = RuleFor(c => c.Method).RequiredText("method", PrivacyDataSubjectRequest.MethodMaxLength);
        _ = RuleFor(c => c.Note).OptionalText("note", PrivacyDataSubjectRequest.NoteMaxLength);
    }
}
