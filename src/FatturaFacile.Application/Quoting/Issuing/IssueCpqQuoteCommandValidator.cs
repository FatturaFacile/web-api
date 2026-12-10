// <copyright file="IssueCpqQuoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Quoting.Issuing;

/// <summary>
/// Validates <see cref="IssueCpqQuoteCommand"/> (Laravel "IssueQuoteRequest").
/// </summary>
public sealed class IssueCpqQuoteCommandValidator : AbstractValidator<IssueCpqQuoteCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="IssueCpqQuoteCommandValidator"/> class.
    /// </summary>
    public IssueCpqQuoteCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            ContractRules.Amount(failures, "validity_days", ToAmount(command), Presence.Optional, 1m, 365m);
            if (command.UsePin.HasValue && command.UsePin.Value is null)
            {
                ContractRules.Add(failures, "use_pin", "The use pin field must be true or false.");
            }

            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }

    private static Optional<decimal?> ToAmount(IssueCpqQuoteCommand command) =>
        command.ValidityDays.HasValue ? new Optional<decimal?>(command.ValidityDays.Value) : default;
}
