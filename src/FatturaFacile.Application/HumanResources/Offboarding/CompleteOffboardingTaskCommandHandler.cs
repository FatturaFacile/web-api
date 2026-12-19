// <copyright file="CompleteOffboardingTaskCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Onboarding;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>Handles <see cref="CompleteOffboardingTaskCommand"/>. Completing a done task again changes nothing.</summary>
/// <param name="tasks">The tasks.</param>
/// <param name="checklists">The checklists.</param>
/// <param name="book">The task book.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class CompleteOffboardingTaskCommandHandler(
    IRepository<OnboardingTask> tasks,
    IRepository<OnboardingChecklist> checklists,
    OffboardingTaskBook book,
    ICurrentUserService currentUser,
    TimeProvider clock) : IRequestHandler<CompleteOffboardingTaskCommand, OnboardingTaskDto>
{
    /// <inheritdoc/>
    public Task<OnboardingTaskDto> Handle(CompleteOffboardingTaskCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OnboardingTaskDto> HandleCoreAsync(CompleteOffboardingTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await tasks.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw OnboardingErrors.TaskNotFound();
        var checklist = await checklists.GetByIdAsync(task.OnboardingChecklistId, cancellationToken).ConfigureAwait(false);
        if (checklist is null || !string.Equals(checklist.Kind, OnboardingKinds.Offboarding, StringComparison.Ordinal))
        {
            throw OffboardingErrors.NotOffboardingTask();
        }

        await book.MarkDoneAsync(task, currentUser.UserId, clock.GetUtcNow().UtcDateTime, cancellationToken).ConfigureAwait(false);
        return OffboardingViews.TaskOf(task);
    }
}
