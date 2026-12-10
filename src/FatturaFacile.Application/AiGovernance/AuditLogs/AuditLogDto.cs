// <copyright file="AuditLogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;

namespace FatturaFacile.Application.AiGovernance.AuditLogs;

/// <summary>
/// A record of the AI transparency register with its redacted prompt and response (Laravel "AuditLogResource").
/// </summary>
/// <param name="Id">The record.</param>
/// <param name="ChainSequence">The position in the chain of the company.</param>
/// <param name="PreviousHash">The hash of the previous record.</param>
/// <param name="PayloadHash">The hash of this record.</param>
/// <param name="UserId">The user who triggered the execution.</param>
/// <param name="CorrelationId">The correlation identifier.</param>
/// <param name="FeatureCode">The feature.</param>
/// <param name="DataSensitivityClass">The sensitivity class of the data.</param>
/// <param name="ActionCategory">What the result would change.</param>
/// <param name="ProviderUsed">The provider that served the call.</param>
/// <param name="ModelUsed">The model that served the call.</param>
/// <param name="RegionCode">The region of the call.</param>
/// <param name="IsSovereignRoute">True when the call stayed on a sovereign route.</param>
/// <param name="PiiEntitiesDetectedCount">The number of personal data found.</param>
/// <param name="PiiEntityTypesSummary">The personal data found per kind.</param>
/// <param name="PromptSanitizedPreview">The redacted prompt.</param>
/// <param name="ResponseSanitizedPreview">The redacted response.</param>
/// <param name="Status">The outcome.</param>
/// <param name="RequiresHitl">True when a human has to review the result.</param>
/// <param name="HitlStatus">The review state.</param>
/// <param name="HitlReviewedBy">The reviewer.</param>
/// <param name="HitlReviewedAt">The time of the review.</param>
/// <param name="HitlNotes">The notes of the reviewer.</param>
/// <param name="LatencyMs">The duration of the call in milliseconds.</param>
/// <param name="CreatedAt">The time of the execution.</param>
/// <param name="ContentIntact">True when the content of the record still matches its hash.</param>
public sealed record AuditLogDto(
    Guid Id,
    int ChainSequence,
    string PreviousHash,
    string PayloadHash,
    Guid? UserId,
    string CorrelationId,
    string FeatureCode,
    string DataSensitivityClass,
    string ActionCategory,
    string? ProviderUsed,
    string? ModelUsed,
    string? RegionCode,
    bool IsSovereignRoute,
    int PiiEntitiesDetectedCount,
    IReadOnlyDictionary<string, int> PiiEntityTypesSummary,
    string? PromptSanitizedPreview,
    string? ResponseSanitizedPreview,
    string Status,
    bool RequiresHitl,
    string HitlStatus,
    Guid? HitlReviewedBy,
    DateTime? HitlReviewedAt,
    string? HitlNotes,
    int LatencyMs,
    DateTime CreatedAt,
    bool ContentIntact)
{
    /// <summary>Presents a record.</summary>
    /// <param name="log">The record.</param>
    /// <returns>The DTO.</returns>
    public static AuditLogDto From(AiAuditLog log)
    {
        ArgumentNullException.ThrowIfNull(log);
        return new AuditLogDto(
            log.Id,
            log.ChainSequence,
            log.PreviousHash,
            log.PayloadHash,
            log.UserId,
            log.CorrelationId,
            log.FeatureCode,
            log.DataSensitivityClass,
            log.ActionCategory,
            log.ProviderUsed,
            log.ModelUsed,
            log.RegionCode,
            log.IsSovereignRoute,
            log.PiiEntitiesDetectedCount,
            log.PiiEntityTypesSummary(),
            log.PromptSanitizedPreview,
            log.ResponseSanitizedPreview,
            log.Status,
            log.RequiresHitl,
            log.HitlStatus,
            log.HitlReviewedBy,
            log.HitlReviewedAt,
            log.HitlNotes,
            log.LatencyMs,
            log.CreatedAt,
            string.Equals(log.ExpectedHash(), log.PayloadHash, StringComparison.Ordinal));
    }
}
