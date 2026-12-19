// <copyright file="LmRequestViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Builds the views of leave requests: the employee, the department, the approval steps, and the protected fields in the clear.</summary>
/// <param name="employees">The employees.</param>
/// <param name="departments">The departments.</param>
/// <param name="steps">The approval steps.</param>
/// <param name="secrets">The protector of the sensitive fields.</param>
/// <param name="mapper">The mapper.</param>
[SuppressMessage("Major Code Smell", "S4457:Parameter validation in \"async\"/\"await\" methods should be done in non-async methods", Justification = "Awaited inline.")]
public sealed class LmRequestViews(IRepository<Employee> employees, IRepository<Department> departments, IRepository<LmRequestApprovalStep> steps, LmSecrets secrets, IMapper mapper)
{
    /// <summary>Builds the view of a request.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public async Task<LmRequestDto> ViewAsync(LmLeaveRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return (await ViewManyAsync([request], cancellationToken).ConfigureAwait(false))[0];
    }

    /// <summary>Builds the views of requests, in the order given.</summary>
    /// <param name="requests">The requests.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views.</returns>
    public async Task<IReadOnlyList<LmRequestDto>> ViewManyAsync(IReadOnlyList<LmLeaveRequest> requests, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(requests);
        Guid[] employeeIds = [.. requests.Select(x => x.EmployeeId).Distinct()];
        Guid[] departmentIds = [.. requests.Where(x => x.DepartmentId is not null).Select(x => x.DepartmentId!.Value).Distinct()];
        Guid[] requestIds = [.. requests.Select(x => x.Id)];
        var people = (await employees.ListAsync(x => employeeIds.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        var units = (await departments.ListAsync(x => departmentIds.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        var found = (await steps.ListAsync(x => requestIds.Contains(x.LeaveRequestId), cancellationToken).ConfigureAwait(false)).ToLookup(x => x.LeaveRequestId);
        return
        [
            .. requests.Select(x => View(
                x,
                people.GetValueOrDefault(x.EmployeeId),
                x.DepartmentId is { } own ? units.GetValueOrDefault(own) : null,
                [.. found[x.Id].OrderBy(s => s.StepOrder)])),
        ];
    }

    private LmRequestDto View(LmLeaveRequest source, Employee? employee, Department? department, IReadOnlyList<LmRequestApprovalStep> approvalSteps) => new()
    {
        Id = source.Id,
        RequestNumber = source.RequestNumber,
        EmployeeId = source.EmployeeId,
        EmployeeName = employee?.FullName,
        EmployeeNumber = employee?.EmployeeNumber,
        DepartmentId = source.DepartmentId,
        DepartmentName = department?.Name,
        PolicyId = source.PolicyId,
        LedgerId = source.LedgerId,
        Country = source.Country,
        LeaveType = source.LeaveType,
        StartDate = LmDates.Text(source.StartDate),
        EndDate = LmDates.Text(source.EndDate),
        HalfDayOrHourlyDuration = source.HalfDayOrHourlyDuration,
        DurationUnit = source.DurationUnit,
        RequestedDays = source.RequestedDays,
        RequestedHours = source.RequestedHours,
        Status = source.Status,
        InpsMedicalCertificateProtocolNumber = secrets.Reveal(source.InpsMedicalCertificateProtocolNumber),
        SuvaClaimNumber = secrets.Reveal(source.SuvaClaimNumber),
        InailClaimNumber = secrets.Reveal(source.InailClaimNumber),
        MedicalCertificateDocId = source.MedicalCertificateDocId,
        CertificateIssueDate = source.CertificateIssueDate is { } issued ? LmDates.Text(issued) : null,
        IsAccidentOccupational = source.IsAccidentOccupational,
        IsFaultAbsence = source.IsFaultAbsence,
        IsPregnancyRelated = source.IsPregnancyRelated,
        IjmKtgWaitingDays = source.IjmKtgWaitingDays,
        IpgEoAllowanceCode = source.IpgEoAllowanceCode,
        Legge104BeneficiaryRef = secrets.Reveal(source.Legge104BeneficiaryRef),
        IndemnityBreakdown = LmRequestJson.Read<LmIndemnityDto>(source.IndemnityBreakdownJson),
        StaffingCheckResult = LmRequestJson.Read<LmStaffingCheckDto>(source.StaffingCheckResultJson),
        WorkflowInstanceId = source.WorkflowInstanceId,
        IsLocked = source.IsLocked,
        ApprovedAt = source.ApprovedAt,
        RejectionReason = secrets.Reveal(source.RejectionReason),
        Notes = secrets.Reveal(source.Notes),
        ApprovalSteps = [.. approvalSteps.Select(mapper.Map<LmApprovalStepDto>)],
    };
}
