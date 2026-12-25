// <copyright file="IntercompanyRunWorkflows.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The workflow of a consolidation run: draft, calculating, review, then locked (the official run of the period) and posted. A run
/// without a workflow row is a draft at version 1 (locked when the consolidation itself is locked); reading never writes. A locked or
/// posted run cannot be changed: it can only be reopened with a written reason.
/// </summary>
/// <param name="workflows">The workflow states.</param>
/// <param name="events">The audit trail.</param>
/// <param name="adjustments">The manual adjustments.</param>
/// <param name="mapper">The mapper.</param>
public sealed class IntercompanyRunWorkflows(
    IRepository<IntercompanyRunWorkflow> workflows,
    IRepository<IntercompanyRunWorkflowEvent> events,
    IRepository<IntercompanyManualAdjustment> adjustments,
    IMapper mapper)
{
    private static readonly Dictionary<string, IReadOnlyList<string>> Transitions = new(StringComparer.Ordinal)
    {
        [IntercompanyVocabulary.Draft] = [IntercompanyVocabulary.Calculating],
        [IntercompanyVocabulary.Calculating] = [IntercompanyVocabulary.Review, IntercompanyVocabulary.Draft],
        [IntercompanyVocabulary.Review] = [IntercompanyVocabulary.Locked, IntercompanyVocabulary.Calculating],
        [IntercompanyVocabulary.Locked] = [IntercompanyVocabulary.Posted],
        [IntercompanyVocabulary.Posted] = [],
    };

    /// <summary>Gets the status a run is in.</summary>
    /// <param name="run">The run.</param>
    /// <param name="workflow">Its workflow row, if any.</param>
    /// <returns>The status.</returns>
    public static string StatusOf(ConsolidationRun run, IntercompanyRunWorkflow? workflow)
    {
        ArgumentNullException.ThrowIfNull(run);
        var status = workflow?.Status ?? IntercompanyVocabulary.Draft;
        return run.IsLocked && !IsClosed(status) ? IntercompanyVocabulary.Locked : status;
    }

    /// <summary>Gets the statuses a status can move to.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The targets.</returns>
    public static IReadOnlyList<string> Allowed(string status) => Transitions.GetValueOrDefault(status, []);

    /// <summary>Tells whether a status no longer accepts changes.</summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> for locked and posted.</returns>
    public static bool IsClosed(string status) =>
        string.Equals(status, IntercompanyVocabulary.Locked, StringComparison.Ordinal) || string.Equals(status, IntercompanyVocabulary.Posted, StringComparison.Ordinal);

    /// <summary>Reads the tracked workflow row of a run.</summary>
    /// <param name="runId">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The row, or <see langword="null"/> before the first transition.</returns>
    public async Task<IntercompanyRunWorkflow?> FindAsync(Guid runId, CancellationToken cancellationToken)
    {
        var row = (await workflows.ListAsync(w => w.RunId == runId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return row is null ? null : await workflows.GetByIdAsync(row.Id, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads the row of a run that is about to move, checking the version the caller saw.</summary>
    /// <param name="runId">The run.</param>
    /// <param name="expectedVersion">The version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The row, or <see langword="null"/> before the first transition.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">The version is old.</exception>
    public async Task<IntercompanyRunWorkflow?> FindAtAsync(Guid runId, int expectedVersion, CancellationToken cancellationToken)
    {
        var row = await FindAsync(runId, cancellationToken).ConfigureAwait(false);
        return (row?.Version ?? 1) == expectedVersion ? row : throw IntercompanyErrors.StaleVersion();
    }

    /// <summary>Refuses a change to a locked or posted run.</summary>
    /// <param name="run">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the run can be changed.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">The run is locked.</exception>
    public Task EnsureEditableAsync(ConsolidationRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return EnsureEditableCoreAsync(run, cancellationToken);
    }

    /// <summary>Records a transition: the row moves, its version grows and the audit trail gets an event. Nothing is saved.</summary>
    /// <param name="run">The run.</param>
    /// <param name="workflow">The row, if any.</param>
    /// <param name="move">The transition.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the transition is recorded.</returns>
    public Task MoveAsync(ConsolidationRun run, IntercompanyRunWorkflow? workflow, IntercompanyRunMove move, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(move);
        return MoveCoreAsync(run, workflow, move, cancellationToken);
    }

    /// <summary>Builds the payload of the workflow of a run.</summary>
    /// <param name="run">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payload.</returns>
    public Task<IntercompanyRunWorkflowDto> PresentAsync(ConsolidationRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return PresentCoreAsync(run, cancellationToken);
    }

    private async Task EnsureEditableCoreAsync(ConsolidationRun run, CancellationToken cancellationToken)
    {
        var row = await FindAsync(run.Id, cancellationToken).ConfigureAwait(false);
        if (IsClosed(StatusOf(run, row)))
        {
            throw IntercompanyErrors.RunLocked();
        }
    }

    private async Task MoveCoreAsync(ConsolidationRun run, IntercompanyRunWorkflow? workflow, IntercompanyRunMove move, CancellationToken cancellationToken)
    {
        var row = workflow;
        if (row is null)
        {
            row = new IntercompanyRunWorkflow { RunId = run.Id };
            row.AssignTenant(run.TenantId);
            await workflows.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            workflows.Update(row);
        }

        row.Status = move.To;
        row.Version++;
        var entry = new IntercompanyRunWorkflowEvent
        {
            RunId = run.Id,
            FromStatus = move.From,
            ToStatus = move.To,
            Action = move.Action,
            Reason = move.Reason,
            UserId = move.UserId,
            Sequence = row.Version - 1,
        };
        entry.AssignTenant(run.TenantId);
        await events.AddAsync(entry, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IntercompanyRunWorkflowDto> PresentCoreAsync(ConsolidationRun run, CancellationToken cancellationToken)
    {
        var row = await FindAsync(run.Id, cancellationToken).ConfigureAwait(false);
        var status = StatusOf(run, row);
        var history = await events.ListAsync(e => e.RunId == run.Id, cancellationToken).ConfigureAwait(false);
        var active = await adjustments.ListAsync(a => a.RunId == run.Id && a.Status == IntercompanyVocabulary.Active, cancellationToken).ConfigureAwait(false);
        return new IntercompanyRunWorkflowDto
        {
            RunId = run.Id,
            Status = status,
            Version = row?.Version ?? 1,
            AllowedTransitions = Allowed(status),
            ManualAdjustments = active.Count,
            History = [.. history.OrderBy(e => e.Sequence).Select(mapper.Map<IntercompanyWorkflowEventDto>)],
        };
    }
}
