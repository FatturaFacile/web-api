// <copyright file="ReleaseSalesOrderCreditCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Validates <see cref="ReleaseSalesOrderCreditCommand"/> with the rules of Laravel "CreditReleaseRequest": the notes are
/// required, from 5 to 2000 characters.
/// </summary>
public sealed class ReleaseSalesOrderCreditCommandValidator : AbstractValidator<ReleaseSalesOrderCreditCommand>
{
    /// <summary>
    /// The minimum length of the notes.
    /// </summary>
    public const int NotesMinLength = 5;

    /// <summary>
    /// The maximum length of the notes.
    /// </summary>
    public const int NotesMaxLength = 2000;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReleaseSalesOrderCreditCommandValidator"/> class.
    /// </summary>
    public ReleaseSalesOrderCreditCommandValidator()
    {
        _ = RuleFor(c => c.Notes)
            .NotEmpty()
            .WithMessage("The notes field is required.")
            .OverridePropertyName("notes");
        _ = RuleFor(c => c.Notes)
            .MinimumLength(NotesMinLength)
            .WithMessage("The notes field must be at least 5 characters.")
            .When(c => !string.IsNullOrEmpty(c.Notes))
            .OverridePropertyName("notes");
        _ = RuleFor(c => c.Notes)
            .MaximumLength(NotesMaxLength)
            .WithMessage("The notes field must not be greater than 2000 characters.")
            .OverridePropertyName("notes");
    }
}
