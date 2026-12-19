// <copyright file="ApproveReportCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Validates <see cref="ApproveReportCommand"/>.</summary>
public sealed class ApproveReportCommandValidator : AbstractValidator<ApproveReportCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ApproveReportCommandValidator"/> class.</summary>
    public ApproveReportCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.ApprovedAmount is < 0m)
            {
                context.AddFailure("approved_amount", "The approved amount field must be at least 0.");
            }

            if (command.Comment is { Length: > 1000 })
            {
                context.AddFailure("comment", "The comment field must not be greater than 1000 characters.");
            }
        });
    }
}
