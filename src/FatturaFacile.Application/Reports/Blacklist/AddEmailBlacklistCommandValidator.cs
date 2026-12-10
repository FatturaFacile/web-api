// <copyright file="AddEmailBlacklistCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Reports;
using FluentValidation;

namespace FatturaFacile.Application.Reports.Blacklist;

/// <summary>
/// Validates <see cref="AddEmailBlacklistCommand"/> (Laravel "StoreEmailBlacklistRequest").
/// </summary>
public sealed class AddEmailBlacklistCommandValidator : AbstractValidator<AddEmailBlacklistCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AddEmailBlacklistCommandValidator"/> class.
    /// </summary>
    public AddEmailBlacklistCommandValidator()
    {
        _ = RuleFor(c => c.Email).NotEmpty().EmailAddress().MaximumLength(EmailBlacklistEntry.EmailMaxLength);
        _ = RuleFor(c => c.Reason).NotEmpty().Must(reason => reason is null || EmailBlacklistReasons.All.Contains(reason, StringComparer.Ordinal))
            .WithMessage("The selected reason is invalid.");
        _ = RuleFor(c => c.Notes).MaximumLength(EmailBlacklistEntry.NotesMaxLength);
    }
}
