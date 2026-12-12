// <copyright file="CalculateStampDutyQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.BillsPortfolio;
using FluentValidation;

namespace FatturaFacile.Application.BillsPortfolio.StampRules;

/// <summary>The rules of <see cref="CalculateStampDutyQuery"/> (Laravel "StampCalculationRequest").</summary>
public sealed class CalculateStampDutyQueryValidator : AbstractValidator<CalculateStampDutyQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CalculateStampDutyQueryValidator"/> class.
    /// </summary>
    public CalculateStampDutyQueryValidator()
    {
        this.Check((query, failures) =>
        {
            ContractRules.OneOf(failures, "effect_type", query.EffectType, Presence.Required, EffectTypes.All);
            ContractRules.Amount(failures, "amount", query.Amount, Presence.Required, 0m, 9_999_999_999m);
            ContractRules.Amount(failures, "stamp_duty_declared", query.StampDutyDeclared, Presence.Optional, 0m, 9_999_999m);
            if (query.Country.Value is { } country && (country.Length != 2 || !country.All(char.IsAsciiLetter)))
            {
                ContractRules.Add(failures, "country", "The country field must be 2 letters.");
            }
        });
    }
}
