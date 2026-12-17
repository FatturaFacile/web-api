// <copyright file="HireEmployeeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Employees;

/// <summary>Handles <see cref="HireEmployeeCommand"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="contracts">The contracts.</param>
/// <param name="events">The events.</param>
/// <param name="positions">The positions.</param>
/// <param name="audit">The audit.</param>
/// <param name="academy">The academy.</param>
/// <param name="clock">The clock.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class HireEmployeeCommandHandler(IRepository<Employee> employees, IRepository<EmploymentContract> contracts, IRepository<EmployeeLifecycleEvent> events, IRepository<Position> positions, HrAudit audit, IAcademyErpEventPublisher academy, IDateTimeProvider clock, ICurrentUserService currentUser, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<HireEmployeeCommand, EmployeeDto>
{
    private const string NumberAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    private const decimal EmployerContributionFactor = 1.35m;

    private const decimal StandardWeeklyHours = 40m;

    /// <inheritdoc/>
    public Task<EmployeeDto> Handle(HireEmployeeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private static decimal HourlyRate(decimal salary, decimal weeklyHours) => Round(salary / Math.Max(1m, weeklyHours * 52m));

    private static Employee Create(HireEmployeeCommand request, string number, DateOnly today)
    {
        var firstName = request.FirstName.Value!.Trim();
        var lastName = request.LastName.Value!.Trim();
        var salary = request.BaseAnnualSalary.Value!.Value;
        var weeklyHours = request.WeeklyHours.Or(fallback: null) ?? StandardWeeklyHours;
        var months = request.ProbationMonths.Or(fallback: null) ?? 3;
        var hireDate = request.HireDate.Or(fallback: null) ?? today;
        return new Employee
        {
            UserId = request.UserId.Or(fallback: null),
            EmployeeNumber = number,
            FirstName = firstName,
            LastName = lastName,
            FullName = $"{firstName} {lastName}",
            WorkEmail = request.WorkEmail.Value!,
            DepartmentId = request.DepartmentId.Or(fallback: null),
            TeamId = request.TeamId.Or(fallback: null),
            BusinessUnitId = request.BusinessUnitId.Or(fallback: null),
            CostCenterId = request.CostCenterId.Or(fallback: null),
            PositionId = request.PositionId.Or(fallback: null),
            JobGradeId = request.JobGradeId.Or(fallback: null),
            ManagerId = request.ManagerId.Or(fallback: null),
            EmploymentStatus = months > 0 ? EmploymentStatuses.Probation : EmploymentStatuses.Onboarding,
            EmploymentType = request.EmploymentType.Or(fallback: null) ?? "full_time",
            HireDate = hireDate,
            ProbationEndDate = months > 0 ? hireDate.AddMonths(months) : null,
            BaseAnnualSalary = salary,
            HourlyCostRate = Round(HourlyRate(salary, weeklyHours) * EmployerContributionFactor),
            FteRatio = Round(weeklyHours / StandardWeeklyHours),
        };
    }

    private async Task OpenContractAsync(Employee employee, HireEmployeeCommand request, CancellationToken cancellationToken)
    {
        var weeklyHours = request.WeeklyHours.Or(fallback: null) ?? StandardWeeklyHours;
        var position = employee.PositionId is { } id ? await positions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        await contracts.AddAsync(
            new EmploymentContract
            {
                EmployeeId = employee.Id,
                ContractNumber = $"CTR-{employee.EmployeeNumber}",
                ContractType = request.ContractType.Or(fallback: null) ?? "permanent",
                JobTitle = position?.Title ?? "Specialist",
                JobGradeId = employee.JobGradeId,
                StartDate = employee.HireDate,
                ProbationEndDate = employee.ProbationEndDate,
                WeeklyHours = weeklyHours,
                FtePercentage = Round(weeklyHours / StandardWeeklyHours * 100m),
                BaseAnnualSalary = employee.BaseAnnualSalary,
                HourlyRate = HourlyRate(employee.BaseAnnualSalary, weeklyHours),
                LoadedHourlyCost = employee.HourlyCostRate,
                Currency = employee.Currency,
            },
            cancellationToken).ConfigureAwait(false);
    }

    private async Task<EmployeeDto> HandleCoreAsync(HireEmployeeCommand request, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var number = request.EmployeeNumber.Or(fallback: null)?.Trim();
        if (string.IsNullOrEmpty(number))
        {
            number = string.Create(CultureInfo.InvariantCulture, $"EMP-{today:yyyyMMdd}-{RandomNumberGenerator.GetString(NumberAlphabet, 5)}");
        }

        if (await employees.AnyAsync(x => x.EmployeeNumber == number, cancellationToken).ConfigureAwait(false))
        {
            throw HrErrors.EmployeeNumberExists();
        }

        var user = request.UserId.Or(fallback: null);
        if (user is not null && await employees.AnyAsync(x => x.UserId == user, cancellationToken).ConfigureAwait(false))
        {
            throw HrErrors.UserAlreadyLinked();
        }

        var employee = Create(request, number, today);
        await employees.AddAsync(employee, cancellationToken).ConfigureAwait(false);
        await OpenContractAsync(employee, request, cancellationToken).ConfigureAwait(false);
        await events.AddAsync(
            new EmployeeLifecycleEvent
            {
                EmployeeId = employee.Id,
                EventType = "hiring",
                EffectiveDate = employee.HireDate,
                FromStatus = "candidate",
                ToStatus = employee.EmploymentStatus,
                ToDepartmentId = employee.DepartmentId,
                ToPositionId = employee.PositionId,
                ToJobGradeId = employee.JobGradeId,
                FromSalary = 0m,
                ToSalary = employee.BaseAnnualSalary,
                Reason = "Initial Hiring & Onboarding",
                InitiatedByUserId = currentUser.UserId,
            },
            cancellationToken).ConfigureAwait(false);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["employee_number"] = number, ["employment_status"] = employee.EmploymentStatus };
        await audit.AppendAsync("HR_EMPLOYEE_HIRED", nameof(Employee), employee.Id, details, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await academy.PublishAsync(
            AcademyErpEvents.EmployeeHired,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["employee_id"] = employee.Id },
            cancellationToken).ConfigureAwait(false);
        return mapper.Map<EmployeeDto>(employee);
    }
}
