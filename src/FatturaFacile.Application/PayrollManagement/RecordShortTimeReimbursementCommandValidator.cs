// <copyright file="RecordShortTimeReimbursementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Checks <see cref="RecordShortTimeReimbursementCommand"/>.</summary>
public sealed class RecordShortTimeReimbursementCommandValidator : AbstractValidator<RecordShortTimeReimbursementCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordShortTimeReimbursementCommandValidator"/> class.</summary>
    public RecordShortTimeReimbursementCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.Amount.Value is not { } amount)
            {
                context.AddFailure("amount", "The amount field is required.");
            }
            else if (amount < 0m)
            {
                context.AddFailure("amount", "The amount field must be at least 0.");
            }
        });
    }
}
