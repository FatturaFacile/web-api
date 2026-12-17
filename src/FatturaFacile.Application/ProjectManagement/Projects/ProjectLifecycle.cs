// <copyright file="ProjectLifecycle.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>
/// The status lifecycle of a project: draft, planned or approved to active (start), on hold (pause), active again
/// (resume), completed (complete); planning and cancelling only through the status endpoint.
/// </summary>
/// <param name="history">The status history.</param>
/// <param name="journal">The audit trail.</param>
/// <param name="clock">The clock.</param>
public sealed class ProjectLifecycle(IRepository<PrjStatusHistory> history, PrjJournal journal, TimeProvider clock)
{
    /// <summary>Runs a transition.</summary>
    /// <param name="project">The project.</param>
    /// <param name="transition">The transition.</param>
    /// <param name="reason">The reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.ConflictException">The current status does not allow it.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The transition is unknown.</exception>
    public Task ApplyAsync(PrjProject project, ProjectTransition transition, string? reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(project);
        var (action, allowed, target) = transition switch
        {
            ProjectTransition.Start => ("start", new[] { PrjVocabulary.Draft, PrjVocabulary.Planned, PrjVocabulary.Approved }, PrjVocabulary.Active),
            ProjectTransition.Pause => ("pause", [PrjVocabulary.Active], PrjVocabulary.OnHold),
            ProjectTransition.Resume => ("resume", [PrjVocabulary.OnHold], PrjVocabulary.Active),
            ProjectTransition.Complete => ("complete", [PrjVocabulary.Active, PrjVocabulary.OnHold], PrjVocabulary.Completed),
            _ => throw new ArgumentOutOfRangeException(nameof(transition)),
        };
        if (!allowed.Contains(project.Status, StringComparer.Ordinal))
        {
            throw PrjErrors.CannotTransition(action, project.Status);
        }

        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        if (transition == ProjectTransition.Start)
        {
            project.ActualStartDate ??= today;
        }
        else if (transition == ProjectTransition.Complete)
        {
            project.ActualEndDate = today;
            project.ProgressPercentage = 100m;
        }

        return MoveAsync(project, target, $"project_{action}", reason, cancellationToken);
    }

    /// <summary>Moves a project to a target status.</summary>
    /// <param name="project">The project.</param>
    /// <param name="target">The target, one of <see cref="PrjVocabulary.StatusTargets"/>.</param>
    /// <param name="reason">The reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.ConflictException">The current status does not allow it.</exception>
    public Task ChangeAsync(PrjProject project, string target, string? reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(project);
        if (string.Equals(project.Status, target, StringComparison.Ordinal))
        {
            return Task.CompletedTask;
        }

        ProjectTransition? step = target switch
        {
            PrjVocabulary.Active when string.Equals(project.Status, PrjVocabulary.OnHold, StringComparison.Ordinal) => ProjectTransition.Resume,
            PrjVocabulary.Active => ProjectTransition.Start,
            PrjVocabulary.OnHold => ProjectTransition.Pause,
            PrjVocabulary.Completed => ProjectTransition.Complete,
            _ => null,
        };
        if (step is { } transition)
        {
            return ApplyAsync(project, transition, reason, cancellationToken);
        }

        string[] allowed = string.Equals(target, PrjVocabulary.Planned, StringComparison.Ordinal)
            ? [PrjVocabulary.Draft]
            : [PrjVocabulary.Draft, PrjVocabulary.Planned, PrjVocabulary.Approved, PrjVocabulary.Active, PrjVocabulary.OnHold];
        return allowed.Contains(project.Status, StringComparer.Ordinal)
            ? MoveAsync(project, target, $"project_{target}", reason, cancellationToken)
            : throw PrjErrors.CannotChangeStatus(project.Status, target);
    }

    private async Task MoveAsync(PrjProject project, string target, string eventType, string? reason, CancellationToken cancellationToken)
    {
        var previous = project.Status;
        project.Status = target;
        var row = new PrjStatusHistory { ProjectId = project.Id, FromStatus = previous, ToStatus = target, ChangeReason = reason };
        row.AssignCompany(project.CompanyId);
        await history.AddAsync(row, cancellationToken).ConfigureAwait(false);
        var suffix = string.IsNullOrEmpty(reason) ? string.Empty : $" ({reason})";
        await journal.RecordAsync(
            project,
            eventType,
            $"Project status {previous} -> {target}{suffix}",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = previous },
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = target },
            cancellationToken).ConfigureAwait(false);
    }
}
