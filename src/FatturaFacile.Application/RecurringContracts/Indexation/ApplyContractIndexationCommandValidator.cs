// <copyright file="ApplyContractIndexationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.RecurringContracts.Indexation;

/// <summary>
/// Validates <see cref="ApplyContractIndexationCommand"/>: the rate is required and must exist in the company.
/// </summary>
public sealed class ApplyContractIndexationCommandValidator : AbstractValidator<ApplyContractIndexationCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ApplyContractIndexationCommandValidator"/> class.
    /// </summary>
    /// <param name="rates">The published rates.</param>
    public ApplyContractIndexationCommandValidator(IRepository<PriceIndexRate> rates)
    {
        ArgumentNullException.ThrowIfNull(rates);
        _ = RuleFor(c => c).CustomAsync(async (command, context, cancellationToken) =>
        {
            var failures = new List<ValidationFailure>();
            if (ContractRules.Filled(failures, "price_index_rate_id", command.PriceIndexRateId, Presence.Required)
                && command.PriceIndexRateId.Value is { } id
                && !await rates.AnyAsync(r => r.Id == id, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "price_index_rate_id", "The selected price index rate id is invalid.");
            }

            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
