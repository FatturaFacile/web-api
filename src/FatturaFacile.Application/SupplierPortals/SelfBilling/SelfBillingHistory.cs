// <copyright file="SelfBillingHistory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>
/// One row of history per step of an agreement or run, plus the activity log of the supplier. Payloads hold ids, statuses,
/// numbers and counts, never free text of people. The caller saves.
/// </summary>
/// <param name="store">The records.</param>
/// <param name="activity">The activity log.</param>
/// <param name="currentUser">The acting person.</param>
public sealed class SelfBillingHistory(SelfBillingStore store, SupplierActivityRecorder activity, ICurrentUserService currentUser)
{
    /// <summary>Records a step of an agreement.</summary>
    /// <param name="agreement">The agreement.</param>
    /// <param name="action">What happened.</param>
    /// <param name="fromStatus">The status before.</param>
    /// <param name="payload">Ids and counts.</param>
    /// <param name="actorType">Who acted.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AgreementAsync(SelfBillingAgreement agreement, string action, string? fromStatus, IReadOnlyDictionary<string, object?>? payload, string actorType, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        return RecordAsync(new SelfBillingEvent { SubjectType = SelfBillingVocabulary.AgreementSubject, SubjectId = agreement.Id, Action = action, FromStatus = fromStatus, ToStatus = agreement.Status, ActorType = actorType }, agreement.TenantId, agreement.SupplierId, payload, cancellationToken);
    }

    /// <summary>Records a step of a run.</summary>
    /// <param name="run">The run.</param>
    /// <param name="action">What happened.</param>
    /// <param name="fromStatus">The status before.</param>
    /// <param name="payload">Ids and counts.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RunAsync(SelfBillingRun run, string action, string? fromStatus, IReadOnlyDictionary<string, object?>? payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        var actorType = currentUser.UserId is null ? SelfBillingVocabulary.SystemActor : SelfBillingVocabulary.UserActor;
        return RecordAsync(new SelfBillingEvent { SubjectType = SelfBillingVocabulary.RunSubject, SubjectId = run.Id, Action = action, FromStatus = fromStatus, ToStatus = run.Status, ActorType = actorType }, run.TenantId, run.SupplierId, payload, cancellationToken);
    }

    private async Task RecordAsync(SelfBillingEvent entry, Guid? tenantId, Guid supplierId, IReadOnlyDictionary<string, object?>? payload, CancellationToken cancellationToken)
    {
        entry.AssignTenant(tenantId);
        entry.ActorId = string.Equals(entry.ActorType, SelfBillingVocabulary.UserActor, StringComparison.Ordinal) ? currentUser.UserId : null;
        entry.Payload = payload is null ? null : JsonSerializer.Serialize(payload);
        await store.Events.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(entry.ActorType, SelfBillingVocabulary.SupplierActor, StringComparison.Ordinal))
        {
            await activity.BuyerAsync(supplierId, "self_billing_" + entry.Action, "self_billing_" + (string.Equals(entry.SubjectType, SelfBillingVocabulary.RunSubject, StringComparison.Ordinal) ? "run" : "agreement"), entry.SubjectId, cancellationToken).ConfigureAwait(false);
        }
    }
}
