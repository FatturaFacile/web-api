// <copyright file="AiAuditLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.ObjectModel;
using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AiGovernance;

/// <summary>
/// One record of the AI transparency register (table "ai_audit_logs", EU AI Act and nLPD): append only and hash chained per
/// tenant. The content of a record never changes and a record is never removed; only the human review fields are written, once,
/// by the review workflow. The register holds counts per kind of personal data and redacted previews, never the personal data.
/// </summary>
public sealed class AiAuditLog : IEntity, ITenantEntity
{
    /// <summary>The longest correlation identifier.</summary>
    public const int CorrelationMaxLength = 64;

    /// <summary>The longest provider, model or region.</summary>
    public const int RouteMaxLength = 80;

    /// <summary>The longest notes of a review.</summary>
    public const int NotesMaxLength = 2000;

    /// <summary>The longest preview kept in the register.</summary>
    public const int PreviewMaxLength = 400;

    private AiAuditLog()
    {
        PreviousHash = AuditHashChain.Genesis;
        PayloadHash = AuditHashChain.Genesis;
        CorrelationId = string.Empty;
        FeatureCode = FeatureCodes.Copilot;
        DataSensitivityClass = DataSensitivityClasses.Internal;
        ActionCategory = ActionCategories.None;
        Status = AuditStatuses.Completed;
        HitlStatus = HitlStatuses.NotRequired;
    }

    /// <inheritdoc/>
    public Guid Id { get; private set; }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the position of the record in the chain of the tenant, from 1.</summary>
    public int ChainSequence { get; private set; }

    /// <summary>Gets the hash of the previous record.</summary>
    public string PreviousHash { get; private set; }

    /// <summary>Gets the hash of this record.</summary>
    public string PayloadHash { get; private set; }

    /// <summary>Gets the user who triggered the execution.</summary>
    public Guid? UserId { get; private set; }

    /// <summary>Gets the correlation identifier.</summary>
    public string CorrelationId { get; private set; }

    /// <summary>Gets the feature.</summary>
    public string FeatureCode { get; private set; }

    /// <summary>Gets the sensitivity class of the data.</summary>
    public string DataSensitivityClass { get; private set; }

    /// <summary>Gets what the result would change.</summary>
    public string ActionCategory { get; private set; }

    /// <summary>Gets the provider that served the call.</summary>
    public string? ProviderUsed { get; private set; }

    /// <summary>Gets the model that served the call.</summary>
    public string? ModelUsed { get; private set; }

    /// <summary>Gets the region of the call.</summary>
    public string? RegionCode { get; private set; }

    /// <summary>Gets a value indicating whether the call stayed on a sovereign route.</summary>
    public bool IsSovereignRoute { get; private set; }

    /// <summary>Gets the number of personal data found.</summary>
    public int PiiEntitiesDetectedCount { get; private set; }

    /// <summary>Gets the personal data found per kind, as a JSON object, or null when none was counted.</summary>
    public string? PiiEntityTypesSummaryJson { get; private set; }

    /// <summary>Gets the redacted prompt.</summary>
    public string? PromptSanitizedPreview { get; private set; }

    /// <summary>Gets the redacted response.</summary>
    public string? ResponseSanitizedPreview { get; private set; }

    /// <summary>Gets the outcome of the execution.</summary>
    public string Status { get; private set; }

    /// <summary>Gets a value indicating whether a human has to review the result.</summary>
    public bool RequiresHitl { get; private set; }

    /// <summary>Gets the review state.</summary>
    public string HitlStatus { get; private set; }

    /// <summary>Gets the reviewer.</summary>
    public Guid? HitlReviewedBy { get; private set; }

    /// <summary>Gets the time of the review.</summary>
    public DateTime? HitlReviewedAt { get; private set; }

    /// <summary>Gets the notes of the reviewer.</summary>
    public string? HitlNotes { get; private set; }

    /// <summary>Gets the duration of the call in milliseconds.</summary>
    public int LatencyMs { get; private set; }

    /// <summary>Gets the creation time, at second precision.</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Gets the time of the last review change.</summary>
    public DateTime? UpdatedAt { get; private set; }

    /// <summary>Creates the next record of the chain of a tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="sequence">The position in the chain, from 1.</param>
    /// <param name="previousHash">The hash of the previous record, or <see cref="AuditHashChain.Genesis"/>.</param>
    /// <param name="entry">What the gateway reports.</param>
    /// <param name="occurredAt">The time of the execution.</param>
    /// <returns>The record, with its hash.</returns>
    public static AiAuditLog Create(Guid? tenantId, int sequence, string previousHash, AiAuditEntry entry, DateTime occurredAt)
    {
        ArgumentNullException.ThrowIfNull(entry);
        ArgumentNullException.ThrowIfNull(previousHash);
        AiGovernanceGuard.Required(entry.CorrelationId, nameof(entry.CorrelationId), nameof(entry));
        ArgumentOutOfRangeException.ThrowIfLessThan(sequence, 1);
        var counts = entry.PiiCounts ?? new Dictionary<string, int>(StringComparer.Ordinal);
        var log = new AiAuditLog
        {
            Id = Guid.CreateVersion7(),
            TenantId = tenantId,
            ChainSequence = sequence,
            PreviousHash = previousHash,
            UserId = entry.UserId,
            CorrelationId = entry.CorrelationId,
            FeatureCode = entry.FeatureCode,
            DataSensitivityClass = entry.DataSensitivityClass,
            ActionCategory = entry.ActionCategory,
            ProviderUsed = entry.ProviderUsed,
            ModelUsed = entry.ModelUsed,
            RegionCode = entry.RegionCode,
            IsSovereignRoute = entry.IsSovereignRoute,
            PiiEntitiesDetectedCount = counts.Values.Sum(),
            PiiEntityTypesSummaryJson = JsonSerializer.Serialize(counts.OrderBy(p => p.Key, StringComparer.Ordinal).ToDictionary(p => p.Key, p => p.Value, StringComparer.Ordinal)),
            PromptSanitizedPreview = Truncate(entry.PromptPreview),
            ResponseSanitizedPreview = Truncate(entry.ResponsePreview),
            Status = entry.Status,
            RequiresHitl = entry.RequiresHitl,
            HitlStatus = entry.HitlStatus,
            LatencyMs = entry.LatencyMs,
            CreatedAt = new DateTime(occurredAt.Ticks - (occurredAt.Ticks % TimeSpan.TicksPerSecond), DateTimeKind.Utc),
        };
        log.PayloadHash = log.ExpectedHash();
        return log;
    }

    /// <summary>Gets the number of personal data found per kind.</summary>
    /// <returns>The counts by kind, sorted by kind.</returns>
    public IReadOnlyDictionary<string, int> PiiEntityTypesSummary()
    {
        var parsed = string.IsNullOrWhiteSpace(PiiEntityTypesSummaryJson) ? null : JsonSerializer.Deserialize<Dictionary<string, int>>(PiiEntityTypesSummaryJson);
        return parsed is null
            ? ReadOnlyDictionary<string, int>.Empty
            : parsed.OrderBy(p => p.Key, StringComparer.Ordinal).ToDictionary(p => p.Key, p => p.Value, StringComparer.Ordinal);
    }

    /// <summary>Computes the hash this record must carry: the SHA-256 of its immutable content chained to the previous hash.</summary>
    /// <returns>The hash.</returns>
    public string ExpectedHash()
    {
        var record = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["tenant_id"] = TenantId?.ToString("D"),
            ["chain_sequence"] = ChainSequence,
            ["correlation_id"] = CorrelationId,
            ["user_id"] = UserId?.ToString("D"),
            ["feature_code"] = FeatureCode,
            ["data_sensitivity_class"] = DataSensitivityClass,
            ["provider_used"] = ProviderUsed,
            ["model_used"] = ModelUsed,
            ["region_code"] = RegionCode,
            ["is_sovereign_route"] = IsSovereignRoute,
            ["pii_entities_detected_count"] = PiiEntitiesDetectedCount,
            ["pii_entity_types_summary"] = PiiEntityTypesSummary(),
            ["prompt_sanitized_preview"] = PromptSanitizedPreview,
            ["response_sanitized_preview"] = ResponseSanitizedPreview,
            ["requires_hitl"] = RequiresHitl,
            ["latency_ms"] = LatencyMs,
            ["created_at"] = CreatedAt.ToString(AuditHashChain.TimeFormat, CultureInfo.InvariantCulture),
        };
        return AuditHashChain.Hash(record, PreviousHash);
    }

    /// <summary>Records the decision of a reviewer. A decision is taken once.</summary>
    /// <param name="approve">True to approve, false to reject.</param>
    /// <param name="reviewer">The reviewer.</param>
    /// <param name="at">The time of the decision.</param>
    /// <param name="notes">The notes of the reviewer.</param>
    /// <exception cref="ConflictException">The record is not waiting for a review.</exception>
    public void Decide(bool approve, Guid? reviewer, DateTime at, string? notes)
    {
        if (!string.Equals(HitlStatus, HitlStatuses.Pending, StringComparison.Ordinal))
        {
            throw new ConflictException("hitl_not_pending", "This AI result is not waiting for a human decision.");
        }

        HitlStatus = approve ? HitlStatuses.Approved : HitlStatuses.Rejected;
        Status = approve ? AuditStatuses.HitlApproved : AuditStatuses.HitlRejected;
        HitlReviewedBy = reviewer;
        HitlReviewedAt = at;
        HitlNotes = notes;
        UpdatedAt = at;
    }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Gives the record an identifier when it has none.</summary>
    public void EnsureIdentity()
    {
        if (Id == Guid.Empty)
        {
            Id = Guid.CreateVersion7();
        }
    }

    private static string? Truncate(string? preview) =>
        preview is null || preview.Length <= PreviewMaxLength ? preview : preview[..PreviewMaxLength];
}
