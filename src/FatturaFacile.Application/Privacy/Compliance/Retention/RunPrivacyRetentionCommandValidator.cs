// <copyright file="RunPrivacyRetentionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;
using FluentValidation;

namespace FatturaFacile.Application.Privacy.Compliance.Retention;

/// <summary>
/// Validates <see cref="RunPrivacyRetentionCommand"/>.
/// </summary>
public sealed class RunPrivacyRetentionCommandValidator : AbstractValidator<RunPrivacyRetentionCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RunPrivacyRetentionCommandValidator"/> class.
    /// </summary>
    public RunPrivacyRetentionCommandValidator()
    {
        _ = RuleFor(c => c.EntryKey).OptionalText("entry_key", PrivacyRetentionPolicy.EntryKeyMaxLength);
    }
}
