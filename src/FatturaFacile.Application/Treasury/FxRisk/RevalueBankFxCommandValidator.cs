// <copyright file="RevalueBankFxCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Treasury.Common;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.FxRisk;

/// <summary>Validates <see cref="RevalueBankFxCommand"/>.</summary>
public sealed class RevalueBankFxCommandValidator : AbstractValidator<RevalueBankFxCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RevalueBankFxCommandValidator"/> class.</summary>
    public RevalueBankFxCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "period_end_date", command.PeriodEndDate, Presence.Required);
            if (command.Currency.Value is not null)
            {
                TreasuryRules.CurrencyCode(failures, "currency", command.Currency);
            }

            if (command.SpotRate.HasValue)
            {
                ContractRules.Add(failures, "spot_rate", "The spot rate field is prohibited.");
            }
        });
    }
}
