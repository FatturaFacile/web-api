// <copyright file="CreateEmployeeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Application.DTOs;
using FatturaFacile.Application.Payroll.Employees;
using FatturaFacile.Domain.Common;
using MediatR;

namespace FatturaFacile.Application.Features.Payroll.Commands;

/// <summary>
/// Handler for <see cref="CreateEmployeeCommand"/>.
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="CreateEmployeeCommandHandler"/> class.
/// </remarks>
/// <param name="employeeStore">The payroll employees.</param>
/// <param name="currentTenantService">The current tenant service.</param>
/// <param name="mapper">The AutoMapper instance.</param>
/// <param name="academy">The Academy ERP event publisher.</param>
public sealed class CreateEmployeeCommandHandler(
    IPayrollEmployeeStore employeeStore,
    ICurrentTenantService currentTenantService,
    IMapper mapper,
    IAcademyErpEventPublisher academy) : IRequestHandler<CreateEmployeeCommand, HrEmployeeDto>
{
    /// <inheritdoc/>
    public Task<HrEmployeeDto> Handle(
        CreateEmployeeCommand request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        return HandleInternalAsync(request, cancellationToken);
    }

    private async Task<HrEmployeeDto> HandleInternalAsync(
        CreateEmployeeCommand request,
        CancellationToken cancellationToken)
    {
        PayrollEmployee employee = new()
        {
            Id = Guid.Empty,
            TenantId = currentTenantService.TenantId,
            EmployeeNumber = request.EmployeeNumber,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            Phone = request.Phone,
            SocialSecurityNumber = request.SocialSecurityNumber,
            DepartmentName = request.DepartmentName,
            JobTitle = request.JobTitle,
            EmploymentStatus = request.EmploymentStatus,
            EmploymentType = request.EmploymentType,
            HireDate = request.HireDate,
            BaseAnnualSalary = request.BaseAnnualSalary,
            HourlyCostRate = request.HourlyCostRate,
            Currency = request.Currency ?? currentTenantService.DefaultCurrency,
            FteRatio = request.FteRatio,
        };

        var id = await employeeStore.SaveAsync(employee, cancellationToken).ConfigureAwait(false);

        await academy.PublishAsync(
            AcademyErpEvents.EmployeeHired,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["employee_id"] = id },
            cancellationToken).ConfigureAwait(false);

        employee.Id = id;
        return mapper.Map<HrEmployeeDto>(employee);
    }
}
