// <copyright file="ParticipantRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>The rules of the fields of a participant (Laravel "SaveParticipantRequest").</summary>
public static class ParticipantRules
{
    private const int JurisdictionLength = 2;

    /// <summary>Checks the fields of a participant that is added.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    public static void CheckNew(ICollection<ValidationFailure> failures, ParticipantFields body)
    {
        ArgumentNullException.ThrowIfNull(body);
        _ = ContractRules.Filled(failures, "subsidiary_company_id", body.SubsidiaryCompanyId, Presence.Required);
        _ = ContractRules.Filled(failures, "subsidiary_bank_account_id", body.SubsidiaryBankAccountId, Presence.Required);
        CheckShared(failures, body);
    }

    /// <summary>Checks the fields of a participant that is changed: the subsidiary and its account cannot change.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    public static void CheckChange(ICollection<ValidationFailure> failures, ParticipantFields body)
    {
        ArgumentNullException.ThrowIfNull(body);
        if (body.SubsidiaryCompanyId.HasValue)
        {
            ContractRules.Add(failures, "subsidiary_company_id", "The subsidiary company id field is prohibited.");
        }

        if (body.SubsidiaryBankAccountId.HasValue)
        {
            ContractRules.Add(failures, "subsidiary_bank_account_id", "The subsidiary bank account id field is prohibited.");
        }

        CheckShared(failures, body);
    }

    private static void CheckShared(ICollection<ValidationFailure> failures, ParticipantFields body)
    {
        if (body.Jurisdiction.Value is { } jurisdiction && !(jurisdiction.Length == JurisdictionLength && jurisdiction.All(char.IsAsciiLetter)))
        {
            ContractRules.Add(
                failures,
                "jurisdiction",
                jurisdiction.Length == JurisdictionLength ? "The jurisdiction field must only contain letters." : "The jurisdiction field must be 2 characters.");
        }

        ContractRules.Amount(failures, "target_floor", body.TargetFloor, Presence.Optional, min: null, max: null);
        ContractRules.Amount(failures, "target_ceiling", body.TargetCeiling, Presence.Optional, min: null, max: null);
    }
}
