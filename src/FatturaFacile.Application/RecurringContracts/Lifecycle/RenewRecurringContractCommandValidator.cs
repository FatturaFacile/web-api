// <copyright file="RenewRecurringContractCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.RecurringContracts.Lifecycle;

/// <summary>
/// Validates <see cref="RenewRecurringContractCommand"/>: the months are optional and at least 1.
/// </summary>
public sealed class RenewRecurringContractCommandValidator : AbstractValidator<RenewRecurringContractCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RenewRecurringContractCommandValidator"/> class.
    /// </summary>
    public RenewRecurringContractCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            ContractRules.WholeNumber(failures, "renewal_months", command.RenewalMonths, Presence.Optional, min: 1);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
