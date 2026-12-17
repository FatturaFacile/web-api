// <copyright file="HrOrganizationPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.HumanResources.Organization;
using FluentValidation;

namespace FatturaFacile.Api.HumanResources;

/// <summary>Reads the bodies of the organisation endpoints.</summary>
public static class HrOrganizationPayload
{
    /// <summary>Reads the body of <see cref="CreateDepartmentCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateDepartmentCommand> DepartmentAsync(JsonElement body, IValidator<CreateDepartmentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateDepartmentCommand
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            ParentId = reader.ReadGuid(body, "parent_id"),
            BusinessUnitId = reader.ReadGuid(body, "business_unit_id"),
            CostCenterId = reader.ReadGuid(body, "cost_center_id"),
            ManagerEmployeeId = reader.ReadGuid(body, "manager_employee_id"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdateDepartmentCommand"/>.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateDepartmentCommand> DepartmentChangeAsync(Guid id, JsonElement body, IValidator<UpdateDepartmentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateDepartmentCommand
        {
            Id = id,
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            ParentId = reader.ReadGuid(body, "parent_id"),
            BusinessUnitId = reader.ReadGuid(body, "business_unit_id"),
            CostCenterId = reader.ReadGuid(body, "cost_center_id"),
            ManagerEmployeeId = reader.ReadGuid(body, "manager_employee_id"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreatePositionCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreatePositionCommand> PositionAsync(JsonElement body, IValidator<CreatePositionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreatePositionCommand
        {
            Code = reader.ReadString(body, "code"),
            Title = reader.ReadString(body, "title"),
            DepartmentId = reader.ReadGuid(body, "department_id"),
            JobGradeId = reader.ReadGuid(body, "job_grade_id"),
            ReportsToPositionId = reader.ReadGuid(body, "reports_to_position_id"),
            HeadcountBudget = reader.ReadInt(body, "headcount_budget"),
            IsCriticalRole = reader.ReadBoolean(body, "is_critical_role"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdatePositionCommand"/>.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdatePositionCommand> PositionChangeAsync(Guid id, JsonElement body, IValidator<UpdatePositionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdatePositionCommand
        {
            Id = id,
            Code = reader.ReadString(body, "code"),
            Title = reader.ReadString(body, "title"),
            DepartmentId = reader.ReadGuid(body, "department_id"),
            JobGradeId = reader.ReadGuid(body, "job_grade_id"),
            ReportsToPositionId = reader.ReadGuid(body, "reports_to_position_id"),
            HeadcountBudget = reader.ReadInt(body, "headcount_budget"),
            IsCriticalRole = reader.ReadBoolean(body, "is_critical_role"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="AssignSuccessorCommand"/>.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AssignSuccessorCommand> SuccessorAsync(Guid id, JsonElement body, IValidator<AssignSuccessorCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AssignSuccessorCommand
        {
            PositionId = id,
            SuccessorEmployeeId = reader.ReadGuid(body, "successor_employee_id"),
            ReadinessLevel = reader.ReadString(body, "readiness_level"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
