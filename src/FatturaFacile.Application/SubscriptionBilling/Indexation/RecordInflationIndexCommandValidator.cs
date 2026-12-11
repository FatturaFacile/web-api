// <copyright file="RecordInflationIndexCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.SubscriptionBilling;
using FluentValidation;

namespace FatturaFacile.Application.SubscriptionBilling.Indexation;

/// <summary>
/// Validates <see cref="RecordInflationIndexCommand"/>, worded like the Laravel inline rules.
/// </summary>
public sealed class RecordInflationIndexCommandValidator : AbstractValidator<RecordInflationIndexCommand>
{
    private const decimal MaxValue = 1_000_000m;

    /// <summary>
    /// Initializes a new instance of the <see cref="RecordInflationIndexCommandValidator"/> class.
    /// </summary>
    public RecordInflationIndexCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "index_type", command.IndexType, Presence.Required, InflationIndexTypes.All);
            ContractRules.Period(failures, "reference_month", command.ReferenceMonth, Presence.Required);
            ContractRules.Amount(failures, "index_value", command.IndexValue, Presence.Required, 0m, MaxValue, minExclusive: true);
            ContractRules.Text(failures, "base_period", command.BasePeriod, Presence.Optional, InflationIndex.BasePeriodMaxLength);
            ContractRules.Text(failures, "source", command.Source, Presence.Optional, InflationIndex.SourceMaxLength);
        });
    }
}
