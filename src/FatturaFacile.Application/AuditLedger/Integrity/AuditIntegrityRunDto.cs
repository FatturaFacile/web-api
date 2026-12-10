// <copyright file="AuditIntegrityRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AuditLedger.Integrity;

/// <summary>
/// A verification run of the audit chain.
/// </summary>
/// <param name="Id">The id.</param>
/// <param name="Trigger">"manual" or "scheduled".</param>
/// <param name="Status">"queued", "running", "completed" or "failed".</param>
/// <param name="Outcome">"valid", "broken_at" or "missing_range" once completed.</param>
/// <param name="BrokenAtSequence">The first sequence that does not verify.</param>
/// <param name="MissingRange">The range of missing sequences.</param>
/// <param name="VerifiedEntries">The entries that verified.</param>
/// <param name="StartedAt">When it started (ISO 8601).</param>
/// <param name="FinishedAt">When it finished (ISO 8601).</param>
public sealed record AuditIntegrityRunDto(
    Guid Id,
    string Trigger,
    string Status,
    string? Outcome,
    long? BrokenAtSequence,
    AuditMissingRangeDto? MissingRange,
    long VerifiedEntries,
    string? StartedAt,
    string? FinishedAt);
