// <copyright file="SavePrivacyRetentionPolicyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;
using FluentValidation;

namespace FatturaFacile.Application.Privacy.Compliance.Retention;

/// <summary>
/// Validates <see cref="SavePrivacyRetentionPolicyCommand"/>.
/// </summary>
public sealed class SavePrivacyRetentionPolicyCommandValidator : AbstractValidator<SavePrivacyRetentionPolicyCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SavePrivacyRetentionPolicyCommandValidator"/> class.
    /// </summary>
    public SavePrivacyRetentionPolicyCommandValidator()
    {
        _ = RuleFor(c => c.RetentionDays).RequiredBetween("retention_days", 1, PrivacyRetentionPolicy.MaxRetentionDays);
        _ = RuleFor(c => c.LegalBasisNote).OptionalText("legal_basis_note", PrivacyRetentionPolicy.NoteMaxLength);
    }
}
