// <copyright file="WorkflowAuditTrail.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Application.Security;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Engine;

/// <summary>The keyed hash chain of the events of an instance.</summary>
/// <param name="entries">The entries.</param>
/// <param name="keyring">The audit keys.</param>
/// <param name="clock">The clock.</param>
public sealed class WorkflowAuditTrail(IRepository<WorkflowAuditEntry> entries, IAuditKeyring keyring, IDateTimeProvider clock)
{
    /// <summary>Appends an event to the chain of the instance.</summary>
    /// <param name="instance">The instance.</param>
    /// <param name="eventType">The event type.</param>
    /// <param name="actorId">The actor id.</param>
    /// <param name="stepId">The step id.</param>
    /// <param name="payload">The payload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task RecordAsync(
        WorkflowInstance instance,
        string eventType,
        Guid? actorId,
        Guid? stepId,
        IReadOnlyDictionary<string, object?> payload,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(instance);
        var tenantId = instance.TenantId!.Value;
        var version = keyring.ActiveVersion;
        var now = clock.UtcNow;
        var entry = new WorkflowAuditEntry
        {
            WorkflowInstanceId = instance.Id,
            WorkflowInstanceStepId = stepId,
            Sequence = ++instance.AuditSequence,
            EventType = eventType,
            EventPayloadJson = AuditChain.ToCanonicalJson(payload),
            ActorUserId = actorId,
            OccurredAt = new DateTime(now.Ticks - (now.Ticks % TimeSpan.TicksPerMillisecond), DateTimeKind.Utc),
            PreviousHash = instance.LastAuditHash ?? keyring.Genesis(tenantId, version),
            KeyVersion = version,
        };
        entry.AssignTenant(tenantId);
        entry.HmacSignature = Sign(tenantId, entry);
        instance.LastAuditHash = entry.HmacSignature;
        return entries.AddAsync(entry, cancellationToken);
    }

    /// <summary>Recomputes the chain of an instance.</summary>
    /// <param name="instance">The instance.</param>
    /// <param name="chain">The chain.</param>
    /// <returns>The result.</returns>
    public WorkflowAuditVerificationDto Verify(WorkflowInstance instance, IReadOnlyList<WorkflowAuditEntry> chain)
    {
        ArgumentNullException.ThrowIfNull(instance);
        ArgumentNullException.ThrowIfNull(chain);
        var tenantId = instance.TenantId!.Value;
        List<string> errors = [];
        var verified = 0;
        string? previous = null;
        var expected = 0;
        foreach (var entry in chain.OrderBy(e => e.Sequence))
        {
            expected++;
            var linked = string.Equals(entry.PreviousHash, previous ?? keyring.Genesis(tenantId, entry.KeyVersion), StringComparison.Ordinal);
            var signed = string.Equals(entry.HmacSignature, Sign(tenantId, entry), StringComparison.Ordinal);
            if (entry.Sequence == expected && linked && signed)
            {
                verified++;
            }
            else
            {
                errors.Add(string.Create(System.Globalization.CultureInfo.InvariantCulture, $"Entry {entry.Sequence} does not match the chain."));
            }

            previous = entry.HmacSignature;
        }

        if (chain.Count != instance.AuditSequence || !string.Equals(previous, instance.LastAuditHash, StringComparison.Ordinal))
        {
            errors.Add("Entries are missing from the end of the chain.");
        }

        return new WorkflowAuditVerificationDto
        {
            IsValid = errors.Count == 0,
            ChainLength = chain.Count,
            VerifiedEntries = verified,
            LastHash = previous,
            Errors = errors,
        };
    }

    private string Sign(Guid tenantId, WorkflowAuditEntry entry)
    {
        var data = new JsonObject
        {
            ["instance"] = entry.WorkflowInstanceId,
            ["step"] = entry.WorkflowInstanceStepId,
            ["sequence"] = entry.Sequence,
            ["event"] = entry.EventType,
            ["payload"] = entry.EventPayloadJson,
            ["actor"] = entry.ActorUserId,
            ["at"] = AuditChain.FormatInstant(entry.OccurredAt),
            ["previous"] = entry.PreviousHash,
        };
        return keyring.Chain(tenantId, entry.KeyVersion, data.ToJsonString());
    }
}
