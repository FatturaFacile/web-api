// <copyright file="CapaRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.Quality.Capa;

/// <summary>The rules shared by raising and changing an action.</summary>
/// <param name="references">The reference checks.</param>
/// <param name="analyses">The root cause analyses.</param>
public sealed class CapaRules(NonconformityReferences references, IRepository<QualityRootCauseAnalysis> analyses)
{
    /// <summary>The longest delay of an effectiveness check, in days.</summary>
    public const int MaxDelayDays = 1095;

    /// <summary>Collects the failures of the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="creating">Whether the action is being raised.</param>
    public static void Check(ICollection<ValidationFailure> failures, CapaFields body, bool creating)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        var required = creating ? Presence.Required : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "title", body.Title, required, 190);
        ContractRules.Text(failures, "description", body.Description, Presence.Optional, 4000);
        _ = ContractRules.Filled(failures, "owner_id", body.OwnerId, required);
        _ = ContractRules.Filled(failures, "due_date", body.DueDate, required);
        ContractRules.Text(failures, "verification_criteria", body.VerificationCriteria, Presence.Optional, 4000);
        ClmValidation.Whole(failures, "verification_delay_days", body.VerificationDelayDays, Presence.Optional, 1, MaxDelayDays);
        if (creating)
        {
            ClmValidation.NotBefore(failures, "effectiveness_check_due_date", body.EffectivenessCheckDueDate.Value, body.DueDate.Value, "due_date");
        }
    }

    /// <summary>Checks that the owner and the analysis belong to the company.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckReferencesAsync(ICollection<ValidationFailure> failures, CapaFields body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        return CheckReferencesCoreAsync(failures, body, cancellationToken);
    }

    private async Task CheckReferencesCoreAsync(ICollection<ValidationFailure> failures, CapaFields body, CancellationToken cancellationToken)
    {
        await references.CheckOwnerAsync(failures, body.OwnerId.Value, cancellationToken).ConfigureAwait(false);
        if (body.RootCauseAnalysisId.Value is { } id && !await analyses.AnyAsync(a => a.Id == id, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "root_cause_analysis_id", "The selected root cause analysis id is invalid.");
        }
    }
}
