// <copyright file="AuditIntegrityStatusDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AuditLedger.Integrity;

/// <summary>
/// The integrity status of the audit ledger of a tenant.
/// </summary>
/// <param name="Status">"valid", "broken_at", "missing_range", "never_verified" or "running".</param>
/// <param name="Tail">The tail of the chain.</param>
/// <param name="RunningRunId">The verification that is running.</param>
/// <param name="LastRun">The latest completed verification.</param>
/// <param name="LastCheckpoint">The latest checkpoint.</param>
/// <param name="Checkpoints">The latest checkpoints, newest first.</param>
public sealed record AuditIntegrityStatusDto(
    string Status,
    AuditTailDto? Tail,
    Guid? RunningRunId,
    AuditIntegrityRunDto? LastRun,
    AuditLastCheckpointDto? LastCheckpoint,
    IReadOnlyList<AuditCheckpointDto> Checkpoints);
