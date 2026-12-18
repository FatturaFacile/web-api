// <copyright file="HrLeavePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.HumanResources.Leave;
using FluentValidation;

namespace FatturaFacile.Api.HumanResources;

/// <summary>Reads the bodies of the leave endpoints.</summary>
public static class HrLeavePayload
{
    /// <summary>Reads the body of <see cref="CreateLeaveTypeCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateLeaveTypeCommand> TypeAsync(JsonElement body, IValidator<CreateLeaveTypeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateLeaveTypeCommand
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Category = reader.ReadString(body, "category"),
            IsPaid = reader.ReadBoolean(body, "is_paid"),
            RequiresApproval = reader.ReadBoolean(body, "requires_approval"),
            RequiresAttachment = reader.ReadBoolean(body, "requires_attachment"),
            AnnualEntitlementHours = reader.ReadDecimal(body, "annual_entitlement_hours"),
            AccrualFrequency = reader.ReadString(body, "accrual_frequency"),
            MaxCarryoverHours = reader.ReadDecimal(body, "max_carryover_hours"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdateLeaveTypeCommand"/>.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateLeaveTypeCommand> TypeChangeAsync(Guid id, JsonElement body, IValidator<UpdateLeaveTypeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateLeaveTypeCommand
        {
            Id = id,
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Category = reader.ReadString(body, "category"),
            IsPaid = reader.ReadBoolean(body, "is_paid"),
            RequiresApproval = reader.ReadBoolean(body, "requires_approval"),
            RequiresAttachment = reader.ReadBoolean(body, "requires_attachment"),
            AnnualEntitlementHours = reader.ReadDecimal(body, "annual_entitlement_hours"),
            AccrualFrequency = reader.ReadString(body, "accrual_frequency"),
            MaxCarryoverHours = reader.ReadDecimal(body, "max_carryover_hours"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateLeaveAccrualPolicyCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateLeaveAccrualPolicyCommand> PolicyAsync(JsonElement body, IValidator<CreateLeaveAccrualPolicyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateLeaveAccrualPolicyCommand
        {
            LeaveTypeId = reader.ReadGuid(body, "leave_type_id"),
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            EmploymentType = reader.ReadString(body, "employment_type"),
            AnnualEntitlementHours = reader.ReadDecimal(body, "annual_entitlement_hours"),
            AccrualFrequency = reader.ReadString(body, "accrual_frequency"),
            ProrateByFte = reader.ReadBoolean(body, "prorate_by_fte"),
            MaxBalanceHours = reader.ReadDecimal(body, "max_balance_hours"),
            MaxCarryoverHours = reader.ReadDecimal(body, "max_carryover_hours"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            SourceReference = reader.ReadString(body, "source_reference"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdateLeaveAccrualPolicyCommand"/>.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateLeaveAccrualPolicyCommand> PolicyChangeAsync(Guid id, JsonElement body, IValidator<UpdateLeaveAccrualPolicyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateLeaveAccrualPolicyCommand
        {
            Id = id,
            LeaveTypeId = reader.ReadGuid(body, "leave_type_id"),
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            EmploymentType = reader.ReadString(body, "employment_type"),
            AnnualEntitlementHours = reader.ReadDecimal(body, "annual_entitlement_hours"),
            AccrualFrequency = reader.ReadString(body, "accrual_frequency"),
            ProrateByFte = reader.ReadBoolean(body, "prorate_by_fte"),
            MaxBalanceHours = reader.ReadDecimal(body, "max_balance_hours"),
            MaxCarryoverHours = reader.ReadDecimal(body, "max_carryover_hours"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            SourceReference = reader.ReadString(body, "source_reference"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the optional body of <see cref="RunLeaveAccrualsCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RunLeaveAccrualsCommand> AccrualsAsync(JsonElement? body, IValidator<RunLeaveAccrualsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = body is { ValueKind: JsonValueKind.Object } sent
            ? new RunLeaveAccrualsCommand { FiscalYear = reader.ReadInt(sent, "fiscal_year"), Month = reader.ReadInt(sent, "month") }
            : new RunLeaveAccrualsCommand();
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SubmitLeaveRequestCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SubmitLeaveRequestCommand> SubmitAsync(JsonElement body, IValidator<SubmitLeaveRequestCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SubmitLeaveRequestCommand
        {
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            LeaveTypeId = reader.ReadGuid(body, "leave_type_id"),
            StartDate = reader.ReadDateOnly(body, "start_date"),
            EndDate = reader.ReadDateOnly(body, "end_date"),
            TotalHours = reader.ReadDecimal(body, "total_hours"),
            Reason = reader.ReadString(body, "reason"),
            MedicalCertificateRef = reader.ReadString(body, "medical_certificate_ref"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the optional body of <see cref="RejectLeaveRequestCommand"/>.</summary>
    /// <param name="id">The request.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RejectLeaveRequestCommand> RejectAsync(Guid id, JsonElement? body, IValidator<RejectLeaveRequestCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = body is { ValueKind: JsonValueKind.Object } sent
            ? new RejectLeaveRequestCommand { Id = id, Reason = reader.ReadString(sent, "reason") }
            : new RejectLeaveRequestCommand { Id = id };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CancelLeaveRequestCommand"/>.</summary>
    /// <param name="id">The request.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CancelLeaveRequestCommand> CancelAsync(Guid id, JsonElement body, IValidator<CancelLeaveRequestCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CancelLeaveRequestCommand { Id = id, Reason = reader.ReadString(body, "reason") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
