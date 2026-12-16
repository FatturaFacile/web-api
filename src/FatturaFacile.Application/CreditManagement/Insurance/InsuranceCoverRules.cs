// <copyright file="InsuranceCoverRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Receivables;
using FluentValidation.Results;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>The rules of an insurance cover (Laravel "InsuranceCoverRequest" and "InsuranceService::normalizeCover").</summary>
public static class InsuranceCoverRules
{
    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="presence">The presence of the mandatory fields: required for a new cover, only when sent for a change.</param>
    public static void Check(ICollection<ValidationFailure> failures, IInsuranceCoverBody body, Presence presence)
    {
        ArgumentNullException.ThrowIfNull(body);
        if (presence == Presence.Required)
        {
            _ = ContractRules.Filled(failures, "customer_id", body.CustomerId, presence);
        }
        else if (body.CustomerId.HasValue)
        {
            ContractRules.Add(failures, "customer_id", "The customer id field is prohibited.");
        }

        ContractRules.Amount(failures, "insured_limit", body.InsuredLimit, presence, 0m, InsurancePolicyRules.MaxAmount, minExclusive: true);
        ContractRules.OneOf(failures, "status", body.Status, Presence.Optional, CreditInsuranceCoverStatuses.All);
        ContractRules.Text(failures, "notes", body.Notes, Presence.Optional, 2000);
    }

    /// <summary>Gives a granted cover the day it was granted and the day it expires when it has none.</summary>
    /// <param name="cover">The cover, with its status already set.</param>
    /// <param name="policy">The policy it is granted under.</param>
    /// <param name="today">The day.</param>
    public static void Normalize(CreditInsuranceCover cover, CreditInsurancePolicy policy, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(cover);
        ArgumentNullException.ThrowIfNull(policy);
        if (string.Equals(cover.Status, CreditInsuranceCoverStatuses.Granted, StringComparison.Ordinal))
        {
            cover.GrantedOn ??= today;
            cover.ExpiresOn ??= policy.EndsOn;
        }
    }

    /// <summary>Copies the sent fields to a cover; a null note or date clears the field.</summary>
    /// <param name="cover">The cover.</param>
    /// <param name="body">The fields.</param>
    public static void Apply(CreditInsuranceCover cover, IInsuranceCoverBody body)
    {
        ArgumentNullException.ThrowIfNull(cover);
        ArgumentNullException.ThrowIfNull(body);
        cover.InsuredLimit = body.InsuredLimit.Value is { } limit ? ReceivablesMath.Round(limit) : cover.InsuredLimit;
        cover.Status = body.Status.Value ?? cover.Status;
        cover.GrantedOn = body.GrantedOn.HasValue ? body.GrantedOn.Value : cover.GrantedOn;
        cover.ExpiresOn = body.ExpiresOn.HasValue ? body.ExpiresOn.Value : cover.ExpiresOn;
        cover.Notes = body.Notes.HasValue ? body.Notes.Value : cover.Notes;
    }
}
