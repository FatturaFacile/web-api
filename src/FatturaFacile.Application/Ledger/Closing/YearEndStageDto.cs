// <copyright file="YearEndStageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Ledger.Closing;

/// <summary>
/// A stage of the year-end closing workflow of a fiscal year and ledger book.
/// </summary>
/// <param name="Stage">The stage number, from 1 to 4.</param>
/// <param name="Key">The key of the stage: "period_lock", "net_result", "closing" or "opening".</param>
/// <param name="Status">"completed", "ready" (the next stage to run) or "blocked" (an earlier stage is not completed).</param>
/// <param name="JournalEntryId">The journal the stage posted, if any.</param>
/// <param name="Summary">The summary figures of a completed stage.</param>
/// <param name="ExecutedBy">The user who ran the stage.</param>
/// <param name="ExecutedAt">The instant the stage ran, ISO 8601.</param>
public sealed record YearEndStageDto(
    int Stage,
    string Key,
    string Status,
    Guid? JournalEntryId,
    JsonElement? Summary,
    Guid? ExecutedBy,
    string? ExecutedAt)
{
    /// <summary>
    /// The status of a stage that ran.
    /// </summary>
    public const string Completed = "completed";

    /// <summary>
    /// The status of the next stage to run.
    /// </summary>
    public const string Ready = "ready";

    /// <summary>
    /// The status of a stage that has to wait for an earlier one.
    /// </summary>
    public const string Blocked = "blocked";
}
