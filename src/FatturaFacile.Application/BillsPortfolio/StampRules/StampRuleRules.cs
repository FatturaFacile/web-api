// <copyright file="StampRuleRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.BillsPortfolio;
using FluentValidation.Results;

namespace FatturaFacile.Application.BillsPortfolio.StampRules;

/// <summary>The rules of a stamp duty rule form (Laravel "StampRuleRequest").</summary>
public static class StampRuleRules
{
    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="presence">Required on creation, required when sent on change.</param>
    public static void Check(ICollection<ValidationFailure> failures, IStampRuleBody body, Presence presence)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Text(failures, "country", body.Country, presence, 2);
        if (body.Country.Value is { } country && (country.Length != 2 || !country.All(char.IsAsciiLetter)))
        {
            ContractRules.Add(failures, "country", "The country field must be 2 letters.");
        }

        ContractRules.OneOf(failures, "effect_type", body.EffectType, presence, EffectTypes.Bills);
        ContractRules.Amount(failures, "rate_per_mille", body.RatePerMille, presence, 0m, 100m);
        ContractRules.Amount(failures, "rounding_unit", body.RoundingUnit, Presence.Optional, 0m, 1_000_000m);
        ContractRules.Amount(failures, "min_amount", body.MinAmount, Presence.Optional, 0m, 100_000m);
        ClmValidation.NotBefore(failures, "valid_to", body.ValidTo.Value, body.ValidFrom.Value, "valid_from");
        ContractRules.Text(failures, "legal_reference", body.LegalReference, Presence.Optional, 160);
    }

    /// <summary>Lays the sent fields on a rule.</summary>
    /// <param name="rule">The rule.</param>
    /// <param name="body">The fields.</param>
    public static void Apply(PortfolioStampRule rule, IStampRuleBody body)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(body);
        rule.Retarget(body.Country.Value?.ToUpperInvariant() ?? rule.Country, body.EffectType.Value ?? rule.EffectType);
        rule.SetDuty(body.RatePerMille.Value ?? rule.RatePerMille, body.RoundingUnit.Value ?? rule.RoundingUnit, body.MinAmount.Value ?? rule.MinAmount);
        rule.SetValidity(
            body.ValidFrom.Or(rule.ValidFrom),
            body.ValidTo.Or(rule.ValidTo),
            body.IsActive.Value ?? rule.IsActive,
            body.LegalReference.Or(rule.LegalReference));
    }
}
