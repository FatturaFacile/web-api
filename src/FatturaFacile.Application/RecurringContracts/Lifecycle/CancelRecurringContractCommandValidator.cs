// <copyright file="CancelRecurringContractCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.RecurringContracts.Lifecycle;

/// <summary>
/// Validates <see cref="CancelRecurringContractCommand"/>: the reason is optional and at most 500 characters.
/// </summary>
public sealed class CancelRecurringContractCommandValidator : AbstractValidator<CancelRecurringContractCommand>
{
    /// <summary>The longest cancellation reason.</summary>
    public const int ReasonMaxLength = 500;

    /// <summary>
    /// Initializes a new instance of the <see cref="CancelRecurringContractCommandValidator"/> class.
    /// </summary>
    public CancelRecurringContractCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            ContractRules.Text(failures, "cancellation_reason", command.CancellationReason, Presence.Optional, ReasonMaxLength);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
