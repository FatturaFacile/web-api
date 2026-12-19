// <copyright file="OffboardingTaskBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>Marks offboarding tasks done and closes the checklist when no task is left open.</summary>
/// <param name="tasks">The tasks.</param>
/// <param name="checklists">The checklists.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class OffboardingTaskBook(IRepository<OnboardingTask> tasks, IRepository<OnboardingChecklist> checklists, IUnitOfWork unitOfWork)
{
    /// <summary>Marks a task done; a task that is done already keeps who did it and when.</summary>
    /// <param name="task">The task.</param>
    /// <param name="actor">The user who did the task.</param>
    /// <param name="now">The current instant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task MarkDoneAsync(OnboardingTask task, Guid? actor, DateTime now, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(task);
        return MarkDoneCoreAsync(task, actor, now, cancellationToken);
    }

    private async Task MarkDoneCoreAsync(OnboardingTask task, Guid? actor, DateTime now, CancellationToken cancellationToken)
    {
        task.CompletedAt ??= now;
        task.CompletedBy ??= actor;
        tasks.Update(task);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var checklistId = task.OnboardingChecklistId;
        if (!await tasks.AnyAsync(x => x.OnboardingChecklistId == checklistId && x.CompletedAt == null, cancellationToken).ConfigureAwait(false)
            && await checklists.GetByIdAsync(checklistId, cancellationToken).ConfigureAwait(false) is { } checklist)
        {
            checklist.CompletedAt = now;
            checklists.Update(checklist);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
