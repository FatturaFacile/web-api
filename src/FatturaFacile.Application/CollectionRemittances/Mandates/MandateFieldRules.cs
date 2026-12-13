// <copyright file="MandateFieldRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.CollectionRemittances;
using FluentValidation.Results;

namespace FatturaFacile.Application.CollectionRemittances.Mandates;

/// <summary>The field rules of a mandate (Laravel "SaveMandateRequest").</summary>
public static class MandateFieldRules
{
    private static readonly string[] Ebill = ["PLANNED", "IN_PROGRESS", "COMPLETED"];

    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="required">The presence of the mandatory fields.</param>
    /// <param name="today">The current day.</param>
    public static void Check(ICollection<ValidationFailure> failures, IMandateBody body, Presence required, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(body);
        _ = ContractRules.Filled(failures, "customer_id", body.CustomerId, required);
        ContractRules.OneOf(failures, "scheme_type", body.SchemeType, required, MandateSchemes.All);
        ContractRules.Text(failures, "creditor_identifier", body.CreditorIdentifier, required, 35);
        ContractRules.Text(failures, "debtor_iban", body.DebtorIban, required, 42);
        ContractRules.Text(failures, "debtor_bic", body.DebtorBic, Presence.Optional, 11);
        ContractRules.Text(failures, "debtor_name", body.DebtorName, required, 140);
        ContractRules.Text(failures, "debtor_address", body.DebtorAddress, Presence.Optional, 500);
        ContractRules.OneOf(failures, "sequence_type", body.SequenceType, Presence.Optional, MandateSequenceTypes.All);
        ContractRules.OneOf(failures, "ebill_transition_status", body.EbillTransitionStatus, Presence.Optional, Ebill);
        if (body.SignedAt.Value > today)
        {
            ContractRules.Add(failures, "signed_at", "The signed at field must be a date before or equal to today.");
        }

        if (body.EsrQrrReferencePrefix.Value is { } prefix && (prefix.Length > 20 || !prefix.All(char.IsAsciiDigit)))
        {
            ContractRules.Add(failures, "esr_qrr_reference_prefix", "The esr qrr reference prefix field format is invalid.");
        }
    }
}
