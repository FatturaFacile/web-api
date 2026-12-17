// <copyright file="CapaBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Quality.Capa;

/// <summary>Reads, raises and moves corrective and preventive actions.</summary>
/// <param name="records">The non-conformities.</param>
/// <param name="actions">The actions.</param>
/// <param name="analyses">The root cause analyses.</param>
public sealed class CapaBook(NonconformityBook records, IRepository<QualityCapaAction> actions, IRepository<QualityRootCauseAnalysis> analyses)
{
    /// <summary>Days after completion when a follow-up action is due if no date is sent.</summary>
    public const int FollowUpDays = 30;

    /// <summary>Gets the non-conformities.</summary>
    public NonconformityBook Records => records;

    /// <summary>Gets an action of the company.</summary>
    /// <param name="id">The action.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored action.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">It does not exist.</exception>
    public async Task<QualityCapaAction> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await actions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw QualityErrors.ActionNotFound();

    /// <summary>Builds the representation of an action.</summary>
    /// <param name="action">The action.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The representation.</returns>
    public async Task<CapaActionDto> DescribeAsync(QualityCapaAction action, CancellationToken cancellationToken) =>
        records.Describe(action, await records.TodayAsync(cancellationToken).ConfigureAwait(false));

    /// <summary>Rejects an analysis of another non-conformity.</summary>
    /// <param name="analysisId">The analysis, if any.</param>
    /// <param name="nonconformityId">The non-conformity of the action, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">It belongs to another one.</exception>
    public async Task EnsureAnalysisBelongsAsync(Guid? analysisId, Guid? nonconformityId, CancellationToken cancellationToken)
    {
        if (analysisId is not { } id)
        {
            return;
        }

        var analysis = await analyses.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (analysis is null || (nonconformityId is { } record && analysis.NonconformityId != record))
        {
            throw QualityErrors.AnalysisMismatch();
        }
    }

    /// <summary>Numbers and stores a new action and moves its non-conformity to the CAPA phase.</summary>
    /// <param name="action">The new action.</param>
    /// <param name="record">The non-conformity, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task OpenAsync(QualityCapaAction action, QualityNonconformity? record, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(action);
        return OpenCoreAsync(action, record, cancellationToken);
    }

    /// <summary>Moves an action to another status, journaling the move.</summary>
    /// <param name="action">The action.</param>
    /// <param name="from">The statuses the move starts from.</param>
    /// <param name="to">The new status.</param>
    /// <param name="ledgerAction">The ledger action.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The non-conformity of the action, if any.</returns>
    public Task<QualityNonconformity?> MoveAsync(QualityCapaAction action, IReadOnlyList<string> from, string to, string ledgerAction, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(action);
        ArgumentNullException.ThrowIfNull(from);
        return MoveCoreAsync(action, from, to, ledgerAction, cancellationToken);
    }

    /// <summary>Gets the non-conformity of an action.</summary>
    /// <param name="action">The action.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The non-conformity, or null for a standalone action.</returns>
    public Task<QualityNonconformity?> RecordOfAsync(QualityCapaAction action, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(action);
        return FindRecordAsync(action.NonconformityId, cancellationToken);
    }

    private async Task<QualityNonconformity?> FindRecordAsync(Guid? id, CancellationToken cancellationToken) =>
        id is { } found ? await records.RequireAsync(found, cancellationToken).ConfigureAwait(false) : null;

    private async Task OpenCoreAsync(QualityCapaAction action, QualityNonconformity? record, CancellationToken cancellationToken)
    {
        var today = await records.TodayAsync(cancellationToken).ConfigureAwait(false);
        var stem = "CAPA-" + today.Year.ToString(CultureInfo.InvariantCulture) + "-";
        var used = await actions.ListAsync(a => a.Number.StartsWith(stem), cancellationToken).ConfigureAwait(false);
        action.Number = ReturnsNumbering.Following(stem, used.Select(a => a.Number));
        action.NonconformityId = record?.Id;
        await actions.AddAsync(action, cancellationToken).ConfigureAwait(false);

        var details = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["type"] = action.Type,
            ["due_date"] = action.DueDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        };
        await records.Journal.AuditAsync("QMS_CAPA_RAISED", nameof(QualityCapaAction), action.Id, details, cancellationToken).ConfigureAwait(false);
        if (record is null)
        {
            return;
        }

        await records.Journal.AdvanceAsync(
            record,
            QualityVocabulary.CapaInProgress,
            [QualityVocabulary.Open, QualityVocabulary.Investigating, QualityVocabulary.Containment, QualityVocabulary.RcaInProgress],
            cancellationToken).ConfigureAwait(false);
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["capa_action_id"] = action.Id, ["number"] = action.Number, ["type"] = action.Type };
        await records.Journal.LogAsync(record, "capa_raised", payload, from: null, to: null, cancellationToken).ConfigureAwait(false);
    }

    private async Task<QualityNonconformity?> MoveCoreAsync(QualityCapaAction action, IReadOnlyList<string> from, string to, string ledgerAction, CancellationToken cancellationToken)
    {
        if (!from.Contains(action.Status, StringComparer.Ordinal))
        {
            throw QualityErrors.ActionStatusExpected(action.Status, string.Join(" / ", from));
        }

        var previous = action.Status;
        action.Status = to;
        actions.Update(action);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["to"] = to, ["result"] = action.EffectivenessResult };
        await records.Journal.AuditAsync(ledgerAction, nameof(QualityCapaAction), action.Id, details, cancellationToken).ConfigureAwait(false);

        var record = await RecordOfAsync(action, cancellationToken).ConfigureAwait(false);
        if (record is not null)
        {
            var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["capa_action_id"] = action.Id, ["number"] = action.Number, ["result"] = action.EffectivenessResult };
            await records.Journal.LogAsync(record, "capa_" + to, payload, previous, to, cancellationToken).ConfigureAwait(false);
        }

        return record;
    }
}
