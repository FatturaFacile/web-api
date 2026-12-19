// <copyright file="ReconcileCardTransactionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Validates <see cref="ReconcileCardTransactionCommand"/>.</summary>
public sealed class ReconcileCardTransactionCommandValidator : AbstractValidator<ReconcileCardTransactionCommand>
{
    private const int MaxMatches = 50;

    /// <summary>Initializes a new instance of the <see cref="ReconcileCardTransactionCommandValidator"/> class.</summary>
    public ReconcileCardTransactionCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrEmpty(command.Action))
            {
                context.AddFailure("action", "The action field is required.");
            }
            else if (!ReconcileCardTransactionCommandHandler.Actions.Contains(command.Action, StringComparer.Ordinal))
            {
                context.AddFailure("action", "The selected action is invalid.");
            }

            var matching = string.Equals(command.Action, ReconcileCardTransactionCommandHandler.Match, StringComparison.Ordinal);
            if (command.Matches is null)
            {
                if (matching)
                {
                    context.AddFailure("matches", "The matches field is required when action is match.");
                }

                return;
            }

            if (command.Matches.Count > MaxMatches)
            {
                context.AddFailure("matches", "The matches field must not have more than 50 items.");
            }

            for (var index = 0; index < command.Matches.Count; index++)
            {
                var path = $"matches.{index.ToString(CultureInfo.InvariantCulture)}";
                if (command.Matches[index].ExpenseLineId is null)
                {
                    context.AddFailure($"{path}.expense_line_id", $"The {path}.expense_line_id field is required.");
                }

                if (command.Matches[index].Amount <= 0m)
                {
                    context.AddFailure($"{path}.amount", $"The {path}.amount field must be greater than 0.");
                }
            }
        });
    }
}
