// <copyright file="GetSecuritiesOverviewQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>Validates <see cref="GetSecuritiesOverviewQuery"/>.</summary>
public sealed class GetSecuritiesOverviewQueryValidator : AbstractValidator<GetSecuritiesOverviewQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetSecuritiesOverviewQueryValidator"/> class.</summary>
    public GetSecuritiesOverviewQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!string.IsNullOrWhiteSpace(query.AsOf) && FxQueryValues.Day(query.AsOf) is null)
            {
                ContractRules.Add(failures, "as_of", "The as of field must be a valid date.");
            }
        });
    }
}
