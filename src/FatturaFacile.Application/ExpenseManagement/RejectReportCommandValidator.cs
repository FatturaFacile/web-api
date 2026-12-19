// <copyright file="RejectReportCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Validates <see cref="RejectReportCommand"/>.</summary>
public sealed class RejectReportCommandValidator : AbstractValidator<RejectReportCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RejectReportCommandValidator"/> class.</summary>
    public RejectReportCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.Reason))
            {
                context.AddFailure("reason", "The reason field is required.");
            }
            else if (command.Reason.Length > 1000)
            {
                context.AddFailure("reason", "The reason field must not be greater than 1000 characters.");
            }

            if (command.Comment is { Length: > 1000 })
            {
                context.AddFailure("comment", "The comment field must not be greater than 1000 characters.");
            }
        });
    }
}
