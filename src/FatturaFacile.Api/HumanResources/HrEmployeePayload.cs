// <copyright file="HrEmployeePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.HumanResources.Employees;
using FluentValidation;

namespace FatturaFacile.Api.HumanResources;

/// <summary>Reads the bodies of the employee endpoints.</summary>
public static class HrEmployeePayload
{
    /// <summary>Reads the body of <see cref="HireEmployeeCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<HireEmployeeCommand> HireAsync(JsonElement body, IValidator<HireEmployeeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new HireEmployeeCommand
        {
            FirstName = reader.ReadString(body, "first_name"),
            LastName = reader.ReadString(body, "last_name"),
            WorkEmail = reader.ReadString(body, "work_email"),
            BaseAnnualSalary = reader.ReadDecimal(body, "base_annual_salary"),
            HireDate = reader.ReadDateOnly(body, "hire_date"),
            EmployeeNumber = reader.ReadString(body, "employee_number"),
            UserId = reader.ReadGuid(body, "user_id"),
            DepartmentId = reader.ReadGuid(body, "department_id"),
            TeamId = reader.ReadGuid(body, "team_id"),
            BusinessUnitId = reader.ReadGuid(body, "business_unit_id"),
            CostCenterId = reader.ReadGuid(body, "cost_center_id"),
            PositionId = reader.ReadGuid(body, "position_id"),
            JobGradeId = reader.ReadGuid(body, "job_grade_id"),
            ManagerId = reader.ReadGuid(body, "manager_id"),
            EmploymentType = reader.ReadString(body, "employment_type"),
            ContractType = reader.ReadString(body, "contract_type"),
            WeeklyHours = reader.ReadDecimal(body, "weekly_hours"),
            ProbationMonths = reader.ReadInt(body, "probation_months"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdateEmployeeCommand"/>.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateEmployeeCommand> ChangeAsync(Guid id, JsonElement body, IValidator<UpdateEmployeeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateEmployeeCommand
        {
            Id = id,
            FirstName = reader.ReadString(body, "first_name"),
            LastName = reader.ReadString(body, "last_name"),
            Phone = reader.ReadString(body, "phone"),
            PersonalEmail = reader.ReadString(body, "personal_email"),
            EmergencyContact = reader.ReadStructure(body, "emergency_contact"),
            Metadata = reader.ReadStructure(body, "metadata"),
            IsEuEeaChCitizen = reader.ReadBoolean(body, "is_eu_eea_ch_citizen"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the optional body of <see cref="CompleteProbationCommand"/>.</summary>
    /// <param name="id">The employee.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CompleteProbationCommand> ProbationAsync(Guid id, JsonElement? body, IValidator<CompleteProbationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var date = body is { ValueKind: JsonValueKind.Object } sent ? reader.ReadDateOnly(sent, "confirmation_date").Or(fallback: null) : null;
        return reader.EnsureTypesAsync(new CompleteProbationCommand(id, date), validator, cancellationToken);
    }
}
