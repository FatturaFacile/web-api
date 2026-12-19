// <copyright file="ReopenPayrollMonthCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="ReopenPayrollMonthCommand"/>.</summary>
public sealed class ReopenPayrollMonthCommandValidator : AbstractValidator<ReopenPayrollMonthCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReopenPayrollMonthCommandValidator"/> class.</summary>
    public ReopenPayrollMonthCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var reason = command.Reason.Value?.Trim();
            if (string.IsNullOrEmpty(reason))
            {
                context.AddFailure("reason", "The reason field is required.");
            }
            else if (reason.Length < ReopenPayrollMonthCommand.MinimumReasonLength)
            {
                context.AddFailure("reason", "The reason field must be at least 5 characters.");
            }
            else if (reason.Length > ReopenPayrollMonthCommand.MaximumReasonLength)
            {
                context.AddFailure("reason", "The reason field must not be greater than 1000 characters.");
            }
        });
    }
}
