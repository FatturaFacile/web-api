// <copyright file="InterestRateRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.DebtCollection;
using FluentValidation.Results;

namespace FatturaFacile.Application.DebtCollection.InterestRates;

/// <summary>The rules of an interest rate period (Laravel "InterestRateRequest").</summary>
public static class InterestRateRules
{
    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    public static void Check(ICollection<ValidationFailure> failures, IInterestRateBody body)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.OneOf(failures, "jurisdiction", body.Jurisdiction, Presence.Required, DebtJurisdictions.All);
        ContractRules.OneOf(failures, "kind", body.Kind, Presence.Optional, InterestKinds.Writable);
        ContractRules.Amount(failures, "base_rate_percent", body.BaseRatePercent, Presence.Required, -5m, 100m);
        ContractRules.Amount(failures, "markup_percent", body.MarkupPercent, Presence.Optional, 0m, 100m);
        _ = ContractRules.Filled(failures, "effective_from", body.EffectiveFrom, Presence.Required);
        ClmValidation.NotBefore(failures, "effective_to", body.EffectiveTo.Value, body.EffectiveFrom.Value, "effective_from");
        ContractRules.Text(failures, "notes", body.Notes, Presence.Optional, 500);
    }

    /// <summary>Copies the fields to a rate.</summary>
    /// <param name="rate">The rate.</param>
    /// <param name="body">The fields.</param>
    public static void Apply(DunningInterestRate rate, IInterestRateBody body)
    {
        ArgumentNullException.ThrowIfNull(rate);
        ArgumentNullException.ThrowIfNull(body);
        rate.Jurisdiction = body.Jurisdiction.Value ?? rate.Jurisdiction;
        rate.Kind = body.Kind.Value ?? InterestKinds.For(rate.Jurisdiction);
        rate.BaseRatePercent = body.BaseRatePercent.Value ?? rate.BaseRatePercent;
        rate.MarkupPercent = body.MarkupPercent.Value ?? 0m;
        rate.EffectiveFrom = body.EffectiveFrom.Value ?? rate.EffectiveFrom;
        rate.EffectiveTo = body.EffectiveTo.Value;
        rate.Notes = body.Notes.Value;
    }
}
