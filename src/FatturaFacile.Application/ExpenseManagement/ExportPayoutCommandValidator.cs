// <copyright file="ExportPayoutCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FluentValidation;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Validates <see cref="ExportPayoutCommand"/>.</summary>
public sealed class ExportPayoutCommandValidator : AbstractValidator<ExportPayoutCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ExportPayoutCommandValidator"/> class.</summary>
    /// <param name="clock">The clock.</param>
    public ExportPayoutCommandValidator(TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.Channel))
            {
                context.AddFailure("channel", "The channel field is required.");
            }
            else if (!ExpensePayoutChannels.All.Contains(command.Channel, StringComparer.Ordinal))
            {
                context.AddFailure("channel", "The selected channel is invalid.");
            }

            if (command.ExecutionDate is { } day && day < DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime))
            {
                context.AddFailure("execution_date", "The execution date field must be a date after or equal to today.");
            }
        });
    }
}
