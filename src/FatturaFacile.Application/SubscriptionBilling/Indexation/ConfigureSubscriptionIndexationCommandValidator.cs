// <copyright file="ConfigureSubscriptionIndexationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.SubscriptionBilling;
using FluentValidation;

namespace FatturaFacile.Application.SubscriptionBilling.Indexation;

/// <summary>
/// Validates <see cref="ConfigureSubscriptionIndexationCommand"/>, worded like the inline rules of the Laravel "IndexationController".
/// </summary>
public sealed class ConfigureSubscriptionIndexationCommandValidator : AbstractValidator<ConfigureSubscriptionIndexationCommand>
{
    private const decimal MaxPercent = 100m;

    /// <summary>
    /// Initializes a new instance of the <see cref="ConfigureSubscriptionIndexationCommandValidator"/> class.
    /// </summary>
    public ConfigureSubscriptionIndexationCommandValidator()
    {
        this.Check((command, failures) =>
        {
            if (!command.IndexationType.HasValue)
            {
                ContractRules.Add(failures, "indexation_type", "The indexation type field must be present.");
            }

            ContractRules.OneOf(failures, "indexation_type", command.IndexationType, Presence.Optional, InflationIndexTypes.All);
            ContractRules.Amount(failures, "indexation_ratio_pct", command.IndexationRatioPct, Presence.Optional, 0m, MaxPercent);
            ContractRules.Amount(failures, "indexation_cap_pct", command.IndexationCapPct, Presence.Optional, 0m, MaxPercent);
            ContractRules.Period(failures, "indexation_base_month", command.IndexationBaseMonth, Presence.Optional);
        });
    }
}
