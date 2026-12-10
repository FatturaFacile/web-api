// <copyright file="WaiveClmObligationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Clm.Obligations;

/// <summary>
/// Validates <see cref="WaiveClmObligationCommand"/> (Laravel "CompleteClmObligationRequest").
/// </summary>
public sealed class WaiveClmObligationCommandValidator : AbstractValidator<WaiveClmObligationCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WaiveClmObligationCommandValidator"/> class.
    /// </summary>
    public WaiveClmObligationCommandValidator()
    {
        _ = RuleFor(c => c.CompletionNotes).MaximumLength(ClmObligationRules.NotesMaxLength);
    }
}
