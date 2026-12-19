// <copyright file="LinkTripExpenseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Travel;

/// <summary>Validates <see cref="LinkTripExpenseCommand"/>.</summary>
public sealed class LinkTripExpenseCommandValidator : AbstractValidator<LinkTripExpenseCommand>
{
    /// <summary>Initializes a new instance of the <see cref="LinkTripExpenseCommandValidator"/> class.</summary>
    public LinkTripExpenseCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.ExpenseId is null)
            {
                context.AddFailure("expense_id", "The expense id field is required.");
            }
        });
    }
}
