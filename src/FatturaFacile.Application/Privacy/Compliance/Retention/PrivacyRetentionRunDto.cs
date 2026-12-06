// <copyright file="PrivacyRetentionRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Privacy.Compliance.Retention;

/// <summary>
/// The execution of a retention policy as exposed by the API.
/// </summary>
/// <param name="Id">The run identifier.</param>
/// <param name="TenantId">The owning tenant.</param>
/// <param name="PolicyId">The policy that ran.</param>
/// <param name="EntryKey">The key of the registered table.</param>
/// <param name="DryRun">Whether the rows were only counted.</param>
/// <param name="MatchedCount">The rows older than the cutoff.</param>
/// <param name="ProcessedCount">The rows anonymised.</param>
/// <param name="Status">The outcome.</param>
/// <param name="StartedAt">When the run started.</param>
/// <param name="FinishedAt">When the run finished.</param>
/// <param name="Details">The details of the run.</param>
/// <param name="TriggeredBy">The user that triggered the run.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
public sealed record PrivacyRetentionRunDto(
    Guid Id,
    Guid? TenantId,
    Guid? PolicyId,
    string EntryKey,
    bool DryRun,
    int MatchedCount,
    int ProcessedCount,
    string Status,
    DateTime StartedAt,
    DateTime? FinishedAt,
    JsonElement? Details,
    Guid? TriggeredBy,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy);
