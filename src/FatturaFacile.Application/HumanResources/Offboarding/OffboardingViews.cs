// <copyright file="OffboardingViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Onboarding;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>The shape in which offboarding checklists, tasks and exit interviews are shown.</summary>
public static class OffboardingViews
{
    /// <summary>Shows an employee.</summary>
    /// <param name="employee">The employee.</param>
    /// <returns>The few fields shown beside an offboarding record.</returns>
    public static OffboardingEmployeeDto EmployeeOf(Employee employee)
    {
        ArgumentNullException.ThrowIfNull(employee);
        return new OffboardingEmployeeDto
        {
            Id = employee.Id,
            EmployeeNumber = employee.EmployeeNumber,
            FullName = employee.FullName,
            DepartmentId = employee.DepartmentId,
            TerminationDate = employee.TerminationDate,
        };
    }

    /// <summary>Shows a task.</summary>
    /// <param name="task">The task.</param>
    /// <returns>The task as the API shows it.</returns>
    public static OnboardingTaskDto TaskOf(OnboardingTask task)
    {
        ArgumentNullException.ThrowIfNull(task);
        return new OnboardingTaskDto
        {
            Id = task.Id,
            OnboardingChecklistId = task.OnboardingChecklistId,
            Title = task.Title,
            Code = task.Code,
            DueOn = task.DueOn,
            SortOrder = task.SortOrder,
            CompletedAt = task.CompletedAt,
            CompletedBy = task.CompletedBy,
        };
    }

    /// <summary>Shows a checklist.</summary>
    /// <param name="checklist">The checklist.</param>
    /// <param name="tasks">The tasks of the checklist, in order.</param>
    /// <param name="employee">The employee who leaves.</param>
    /// <returns>The checklist as the API shows it.</returns>
    public static OffboardingChecklistDto ChecklistOf(OnboardingChecklist checklist, IEnumerable<OnboardingTask> tasks, OffboardingEmployeeDto? employee)
    {
        ArgumentNullException.ThrowIfNull(checklist);
        ArgumentNullException.ThrowIfNull(tasks);
        return new OffboardingChecklistDto
        {
            Id = checklist.Id,
            Kind = checklist.Kind,
            EmployeeId = checklist.EmployeeId,
            OnboardingTemplateId = checklist.OnboardingTemplateId,
            ReferenceDate = checklist.ReferenceDate,
            CompletedAt = checklist.CompletedAt,
            CreatedAt = checklist.CreatedAt,
            Tasks = [.. tasks.Select(TaskOf)],
            Employee = employee,
        };
    }

    /// <summary>Shows an exit interview, with its feedback in the clear.</summary>
    /// <param name="interview">The interview.</param>
    /// <param name="employee">The employee who left.</param>
    /// <param name="protector">The protector the feedback was stored with.</param>
    /// <returns>The interview as the API shows it.</returns>
    public static ExitInterviewDto InterviewOf(ExitInterview interview, OffboardingEmployeeDto? employee, ISecretProtector protector)
    {
        ArgumentNullException.ThrowIfNull(interview);
        ArgumentNullException.ThrowIfNull(protector);
        return new ExitInterviewDto
        {
            Id = interview.Id,
            EmployeeId = interview.EmployeeId,
            OnboardingChecklistId = interview.OnboardingChecklistId,
            InterviewerEmployeeId = interview.InterviewerEmployeeId,
            ConductedOn = interview.ConductedOn,
            ReasonCode = interview.ReasonCode,
            WouldRecommend = interview.WouldRecommend,
            EligibleForRehire = interview.EligibleForRehire,
            SatisfactionRating = interview.SatisfactionRating,
            Feedback = interview.Feedback is null ? null : protector.Unprotect(interview.Feedback),
            CreatedAt = interview.CreatedAt,
            Employee = employee,
        };
    }
}
