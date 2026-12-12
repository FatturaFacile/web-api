// <copyright file="GetF24DeadlinesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Validates <see cref="GetF24DeadlinesQuery"/>.</summary>
public sealed class GetF24DeadlinesQueryValidator : AbstractValidator<GetF24DeadlinesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetF24DeadlinesQueryValidator"/> class.</summary>
    public GetF24DeadlinesQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!string.IsNullOrEmpty(query.Year) && !F24QueryValues.TryInt(query.Year, 2000, 2100, out _))
            {
                ContractRules.Add(failures, "year", "The year field must be between 2000 and 2100.");
            }
        });
    }
}
