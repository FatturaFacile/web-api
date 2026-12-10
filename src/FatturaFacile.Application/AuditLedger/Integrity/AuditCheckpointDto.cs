// <copyright file="AuditCheckpointDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AuditLedger.Integrity;

/// <summary>
/// A checkpoint of the audit chain.
/// </summary>
/// <param name="Id">The id.</param>
/// <param name="Type">"daily" or "period".</param>
/// <param name="PeriodRef">The period the checkpoint closes.</param>
/// <param name="Sequence">The last sequence the checkpoint covers.</param>
/// <param name="Hash">The hash of the chain at the sequence.</param>
/// <param name="Signature">The signature of the checkpoint.</param>
/// <param name="KeyVersion">The key version.</param>
/// <param name="CreatedAt">When it was created (ISO 8601).</param>
/// <param name="AnchoredAt">When it was anchored outside the system (ISO 8601).</param>
/// <param name="AnchorUri">Where it was anchored.</param>
public sealed record AuditCheckpointDto(
    Guid Id,
    string Type,
    string? PeriodRef,
    long Sequence,
    string Hash,
    string Signature,
    int KeyVersion,
    string CreatedAt,
    string? AnchoredAt,
    string? AnchorUri);
