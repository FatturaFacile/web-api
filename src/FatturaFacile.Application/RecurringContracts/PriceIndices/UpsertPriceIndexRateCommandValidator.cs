// <copyright file="UpsertPriceIndexRateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.RecurringContracts;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.RecurringContracts.PriceIndices;

/// <summary>
/// Validates <see cref="UpsertPriceIndexRateCommand"/> (Laravel "StorePriceIndexRateRequest").
/// </summary>
public sealed class UpsertPriceIndexRateCommandValidator : AbstractValidator<UpsertPriceIndexRateCommand>
{
    private const decimal LargestValue = 999999.9999m;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpsertPriceIndexRateCommandValidator"/> class.
    /// </summary>
    public UpsertPriceIndexRateCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            ContractRules.OneOf(failures, "index_type", command.IndexType, Presence.Required, PriceIndexTypes.Published);
            ContractRules.Period(failures, "period", command.Period, Presence.Required);
            ContractRules.Amount(failures, "index_value", command.IndexValue, Presence.Required, min: 0m, max: LargestValue, minExclusive: true);
            ContractRules.Text(failures, "source_reference", command.SourceReference, Presence.Optional, PriceIndexRate.SourceReferenceMaxLength);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
