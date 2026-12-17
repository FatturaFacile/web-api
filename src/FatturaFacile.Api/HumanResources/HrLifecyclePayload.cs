// <copyright file="HrLifecyclePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.HumanResources.Lifecycle;
using FluentValidation;

namespace FatturaFacile.Api.HumanResources;

/// <summary>Reads the bodies of the employee lifecycle endpoints.</summary>
public static class HrLifecyclePayload
{
    /// <summary>Reads the body of <see cref="PromoteEmployeeCommand"/>.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The optional request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<PromoteEmployeeCommand> PromoteAsync(Guid id, JsonElement? body, IValidator<PromoteEmployeeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var sent = ObjectOrEmpty(body);
        var command = new PromoteEmployeeCommand
        {
            EmployeeId = id,
            NewPositionId = reader.ReadGuid(sent, "new_position_id"),
            NewJobGradeId = reader.ReadGuid(sent, "new_job_grade_id"),
            NewBaseAnnualSalary = reader.ReadDecimal(sent, "new_base_annual_salary"),
            EffectiveDate = reader.ReadDateOnly(sent, "effective_date"),
            Reason = reader.ReadString(sent, "reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="TransferEmployeeCommand"/>.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The optional request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<TransferEmployeeCommand> TransferAsync(Guid id, JsonElement? body, IValidator<TransferEmployeeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var sent = ObjectOrEmpty(body);
        var command = new TransferEmployeeCommand
        {
            EmployeeId = id,
            ToDepartmentId = reader.ReadGuid(sent, "to_department_id"),
            ToTeamId = reader.ReadGuid(sent, "to_team_id"),
            ToBusinessUnitId = reader.ReadGuid(sent, "to_business_unit_id"),
            ToCostCenterId = reader.ReadGuid(sent, "to_cost_center_id"),
            ToPositionId = reader.ReadGuid(sent, "to_position_id"),
            ToManagerId = reader.ReadGuid(sent, "to_manager_id"),
            EffectiveDate = reader.ReadDateOnly(sent, "effective_date"),
            Reason = reader.ReadString(sent, "reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="TerminateEmployeeCommand"/>.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The optional request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<TerminateEmployeeCommand> TerminateAsync(Guid id, JsonElement? body, IValidator<TerminateEmployeeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var sent = ObjectOrEmpty(body);
        var command = new TerminateEmployeeCommand
        {
            EmployeeId = id,
            TerminationDate = reader.ReadDateOnly(sent, "termination_date"),
            Reason = reader.ReadString(sent, "reason"),
            StartOffboarding = reader.ReadBoolean(sent, "start_offboarding"),
            NoticeGivenOn = reader.ReadDateOnly(sent, "notice_given_on"),
            TerminatedBy = reader.ReadString(sent, "terminated_by"),
            OffboardingTemplateId = reader.ReadGuid(sent, "offboarding_template_id"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="RehireEmployeeCommand"/>.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The optional request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RehireEmployeeCommand> RehireAsync(Guid id, JsonElement? body, IValidator<RehireEmployeeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var sent = ObjectOrEmpty(body);
        var command = new RehireEmployeeCommand
        {
            EmployeeId = id,
            NewBaseAnnualSalary = reader.ReadDecimal(sent, "new_base_annual_salary"),
            RehireDate = reader.ReadDateOnly(sent, "rehire_date"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="StartStatusPeriodCommand"/>.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The optional request body.</param>
    /// <param name="status">The status of the period.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<StartStatusPeriodCommand> StartPeriodAsync(Guid id, JsonElement? body, string status, IValidator<StartStatusPeriodCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var sent = ObjectOrEmpty(body);
        var command = new StartStatusPeriodCommand
        {
            EmployeeId = id,
            Status = status,
            EffectiveDate = reader.ReadDateOnly(sent, "effective_date"),
            EndsOn = reader.ReadDateOnly(sent, "ends_on"),
            Reason = reader.ReadString(sent, "reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="EndStatusPeriodCommand"/>.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The optional request body.</param>
    /// <param name="status">The status of the period.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<EndStatusPeriodCommand> EndPeriodAsync(Guid id, JsonElement? body, string status, IValidator<EndStatusPeriodCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var sent = ObjectOrEmpty(body);
        var command = new EndStatusPeriodCommand
        {
            EmployeeId = id,
            Status = status,
            EffectiveDate = reader.ReadDateOnly(sent, "effective_date"),
            Reason = reader.ReadString(sent, "reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static JsonElement ObjectOrEmpty(JsonElement? body) =>
        body is { ValueKind: JsonValueKind.Object } sent ? sent : JsonSerializer.SerializeToElement(new Dictionary<string, object?>(StringComparer.Ordinal));
}
