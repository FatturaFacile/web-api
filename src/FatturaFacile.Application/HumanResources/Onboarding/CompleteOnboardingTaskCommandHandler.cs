// <copyright file="CompleteOnboardingTaskCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Onboarding;

/// <summary>Handles <see cref="CompleteOnboardingTaskCommand"/>. Completing a done task again changes nothing.</summary>
/// <param name="actors">The actors.</param>
/// <param name="tasks">The tasks.</param>
/// <param name="checklists">The checklists.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
public sealed class CompleteOnboardingTaskCommandHandler(
    TimeActors actors,
    IRepository<OnboardingTask> tasks,
    IRepository<OnboardingChecklist> checklists,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    TimeProvider clock) : IRequestHandler<CompleteOnboardingTaskCommand, OnboardingTaskDto>
{
    /// <inheritdoc/>
    public Task<OnboardingTaskDto> Handle(CompleteOnboardingTaskCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OnboardingTaskDto> HandleCoreAsync(CompleteOnboardingTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await tasks.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw OnboardingErrors.TaskNotFound();
        var actor = actors.RequireUserId();
        var now = clock.GetUtcNow().UtcDateTime;
        task.CompletedAt ??= now;
        task.CompletedBy ??= actor;
        tasks.Update(task);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (!await tasks.AnyAsync(x => x.OnboardingChecklistId == task.OnboardingChecklistId && x.CompletedAt == null, cancellationToken).ConfigureAwait(false)
            && await checklists.GetByIdAsync(task.OnboardingChecklistId, cancellationToken).ConfigureAwait(false) is { } checklist)
        {
            checklist.CompletedAt = now;
            checklists.Update(checklist);
        }

        return mapper.Map<OnboardingTaskDto>(task);
    }
}
