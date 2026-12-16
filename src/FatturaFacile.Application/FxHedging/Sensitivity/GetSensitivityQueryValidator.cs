// <copyright file="GetSensitivityQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.FxHedging.Sensitivity;

/// <summary>Validates <see cref="GetSensitivityQuery"/>.</summary>
public sealed class GetSensitivityQueryValidator : AbstractValidator<GetSensitivityQuery>
{
    private const int MaxShocks = 12;
    private const decimal MinShock = -90m;
    private const decimal MaxShock = 300m;

    /// <summary>Initializes a new instance of the <see cref="GetSensitivityQueryValidator"/> class.</summary>
    public GetSensitivityQueryValidator()
    {
        this.Check((query, failures) =>
        {
            FxQueryValues.CheckPeriod(failures, query.AsOf, query.HorizonMonths);
            if (query.Shocks.Count == 0)
            {
                ContractRules.Add(failures, "shocks", "The shocks field is required.");
                return;
            }

            if (query.Shocks.Count > MaxShocks)
            {
                ContractRules.Add(failures, "shocks", "The shocks field must not have more than 12 items.");
            }

            foreach (var (currency, raw) in query.Shocks)
            {
                var field = "shocks." + currency;
                if (string.IsNullOrWhiteSpace(raw))
                {
                    ContractRules.Add(failures, field, "The shocks." + currency + " field is required.");
                }
                else if (FxQueryValues.Number(raw) is not { } shock)
                {
                    ContractRules.Add(failures, field, "The shocks." + currency + " field must be a number.");
                }
                else if (shock < MinShock)
                {
                    ContractRules.Add(failures, field, "The shocks." + currency + " field must be at least -90.");
                }
                else if (shock > MaxShock)
                {
                    ContractRules.Add(failures, field, "The shocks." + currency + " field must not be greater than 300.");
                }
            }
        });
    }
}
