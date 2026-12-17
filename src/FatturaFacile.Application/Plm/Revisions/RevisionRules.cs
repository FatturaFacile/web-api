// <copyright file="RevisionRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Plm;
using FluentValidation.Results;

namespace FatturaFacile.Application.Plm.Revisions;

/// <summary>The value rules of the revision forms.</summary>
public static class RevisionRules
{
    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="form">The form.</param>
    /// <param name="labelPresence">Whether the label is required.</param>
    public static void Check(ICollection<ValidationFailure> failures, RevisionFields form, Presence labelPresence)
    {
        ArgumentNullException.ThrowIfNull(form);
        ContractRules.Text(failures, "revision", form.Revision, labelPresence, 20);
        ContractRules.Text(failures, "engineering_part_number", form.EngineeringPartNumber, Presence.Optional, 80);
        ContractRules.Text(failures, "description", form.Description, Presence.Optional, 5000);
        ContractRules.Text(failures, "technical_file_ref", form.TechnicalFileRef, Presence.Optional, 120);
        ContractRules.Text(failures, "change_summary", form.ChangeSummary, Presence.Optional, 2000);
        if (form.LifecycleState.HasValue)
        {
            ContractRules.OneOf(failures, "lifecycle_state", form.LifecycleState, Presence.RequiredWhenSent, PlmVocabulary.LifecycleStates);
        }

        _ = ContractRules.Filled(failures, "rohs_and_reach_compliant", form.RohsAndReachCompliant, Presence.RequiredWhenSent);
        _ = ContractRules.Filled(failures, "conflict_minerals_compliant", form.ConflictMineralsCompliant, Presence.RequiredWhenSent);
    }
}
