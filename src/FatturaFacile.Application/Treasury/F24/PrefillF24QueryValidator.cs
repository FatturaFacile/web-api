// <copyright file="PrefillF24QueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Validates <see cref="PrefillF24Query"/>.</summary>
public sealed class PrefillF24QueryValidator : AbstractValidator<PrefillF24Query>
{
    /// <summary>Initializes a new instance of the <see cref="PrefillF24QueryValidator"/> class.</summary>
    public PrefillF24QueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!F24QueryValues.TryInt(query.Year, 2000, 2100, out _))
            {
                ContractRules.Add(failures, "year", "The year field must be between 2000 and 2100.");
            }

            if (!F24QueryValues.TryInt(query.Month, 1, 12, out _))
            {
                ContractRules.Add(failures, "month", "The month field must be between 1 and 12.");
            }
        });
    }
}
