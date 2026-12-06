// <copyright file="RetentionRunLogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;

namespace FatturaFacile.Application.Privacy.Governance.Retention;

/// <summary>
/// The log of a retention purge run.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="DryRun">Whether the run only counted.</param>
/// <param name="EvaluatedCount">The rows evaluated.</param>
/// <param name="PurgedCount">The rows deleted.</param>
/// <param name="AnonymizedCount">The rows anonymized.</param>
/// <param name="StatutorySkippedCount">The rows kept because of a statutory retention duty.</param>
/// <param name="Details">The outcome per rule.</param>
/// <param name="StartedAt">The start of the run.</param>
/// <param name="FinishedAt">The end of the run.</param>
/// <param name="CreatedAt">The creation instant.</param>
/// <param name="UpdatedAt">The last update instant.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
public sealed record RetentionRunLogDto(
    Guid Id,
    Guid? TenantId,
    bool DryRun,
    int EvaluatedCount,
    int PurgedCount,
    int AnonymizedCount,
    int StatutorySkippedCount,
    IReadOnlyList<RetentionRunDetail> Details,
    DateTime StartedAt,
    DateTime? FinishedAt,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy);
