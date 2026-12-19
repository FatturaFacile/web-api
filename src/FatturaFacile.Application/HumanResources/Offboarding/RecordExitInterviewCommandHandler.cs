// <copyright file="RecordExitInterviewCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>Handles <see cref="RecordExitInterviewCommand"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="interviews">The interviews.</param>
/// <param name="checklists">The checklists.</param>
/// <param name="tasks">The tasks.</param>
/// <param name="book">The task book.</param>
/// <param name="people">The employees shown beside the interview.</param>
/// <param name="protector">The protector the feedback is stored with.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class RecordExitInterviewCommandHandler(
    IRepository<Employee> employees,
    IRepository<ExitInterview> interviews,
    IRepository<OnboardingChecklist> checklists,
    IRepository<OnboardingTask> tasks,
    OffboardingTaskBook book,
    OffboardingEmployees people,
    ISecretProtector protector,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : IRequestHandler<RecordExitInterviewCommand, ExitInterviewDto>
{
    /// <inheritdoc/>
    public Task<ExitInterviewDto> Handle(RecordExitInterviewCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExitInterviewDto> HandleCoreAsync(RecordExitInterviewCommand request, CancellationToken cancellationToken)
    {
        var employeeId = request.EmployeeId.Value!.Value;
        var employee = await employees.GetByIdAsync(employeeId, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.EmployeeNotFound();
        if (!string.Equals(employee.EmploymentStatus, EmploymentStatuses.Terminated, StringComparison.Ordinal))
        {
            throw OffboardingErrors.EmployeeNotLeaving();
        }

        var checklist = (await checklists.ListAsync(x => x.EmployeeId == employeeId && x.Kind == OnboardingKinds.Offboarding, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id).FirstOrDefault();
        var interview = (await interviews.ListAsync(x => x.EmployeeId == employeeId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var isNew = interview is null;
        interview ??= new ExitInterview { EmployeeId = employeeId };
        Fill(interview, request);
        interview.OnboardingChecklistId = checklist?.Id;
        if (isNew)
        {
            await interviews.AddAsync(interview, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            interviews.Update(interview);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (checklist is not null)
        {
            var checklistId = checklist.Id;
            var open = (await tasks.ListAsync(x => x.OnboardingChecklistId == checklistId && x.Code == OffboardingTaskCodes.ExitInterview && x.CompletedAt == null, cancellationToken).ConfigureAwait(false))
                .OrderBy(x => x.SortOrder).ThenBy(x => x.Id).FirstOrDefault();
            if (open is not null)
            {
                await book.MarkDoneAsync(open, currentUser.UserId, clock.GetUtcNow().UtcDateTime, cancellationToken).ConfigureAwait(false);
            }
        }

        var names = await people.ByIdAsync([employeeId], cancellationToken).ConfigureAwait(false);
        return OffboardingViews.InterviewOf(interview, names.GetValueOrDefault(employeeId), protector);
    }

    private void Fill(ExitInterview interview, RecordExitInterviewCommand request)
    {
        interview.ConductedOn = request.ConductedOn.Value!.Value;
        interview.ReasonCode = request.ReasonCode.Value!;
        if (request.InterviewerEmployeeId.HasValue)
        {
            interview.InterviewerEmployeeId = request.InterviewerEmployeeId.Value;
        }

        if (request.WouldRecommend.HasValue)
        {
            interview.WouldRecommend = request.WouldRecommend.Value;
        }

        if (request.EligibleForRehire.HasValue)
        {
            interview.EligibleForRehire = request.EligibleForRehire.Value;
        }

        if (request.SatisfactionRating.HasValue)
        {
            interview.SatisfactionRating = request.SatisfactionRating.Value;
        }

        if (request.Feedback.HasValue)
        {
            interview.Feedback = request.Feedback.Value is { } feedback ? protector.Protect(feedback) : null;
        }
    }
}
