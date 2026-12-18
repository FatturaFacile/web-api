// <copyright file="ListNightWorkBalancesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Validates <see cref="ListNightWorkBalancesQuery"/>.</summary>
public sealed class ListNightWorkBalancesQueryValidator : AbstractValidator<ListNightWorkBalancesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListNightWorkBalancesQueryValidator"/> class.</summary>
    public ListNightWorkBalancesQueryValidator()
    {
        this.Check<ListNightWorkBalancesQuery>((query, failures) =>
        {
            if (query.Year is { } year && year is < TimeRulesValidation.MinimumYear or > TimeRulesValidation.MaximumYear)
            {
                ContractRules.Add(failures, "year", $"The year field must be between {TimeRulesValidation.MinimumYear} and {TimeRulesValidation.MaximumYear}.");
            }
        });
    }
}
