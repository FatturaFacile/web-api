// <copyright file="CompleteClmObligationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Clm.Obligations;

/// <summary>
/// Validates <see cref="CompleteClmObligationCommand"/> (Laravel "CompleteClmObligationRequest").
/// </summary>
public sealed class CompleteClmObligationCommandValidator : AbstractValidator<CompleteClmObligationCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CompleteClmObligationCommandValidator"/> class.
    /// </summary>
    public CompleteClmObligationCommandValidator()
    {
        _ = RuleFor(c => c.CompletionNotes).MaximumLength(ClmObligationRules.NotesMaxLength);
    }
}
