// <copyright file="LeaveManagementPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.LeaveManagement;
using FluentValidation;

namespace FatturaFacile.Api.LeaveManagement;

/// <summary>Reads the bodies of the leave management endpoints.</summary>
public static class LeaveManagementPayload
{
    /// <summary>Reads the body of <see cref="SaveApprovalChainCommand"/>.</summary>
    /// <param name="id">The chain to replace, or null to create one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveApprovalChainCommand> ChainAsync(Guid? id, JsonElement body, IValidator<SaveApprovalChainCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveApprovalChainCommand
        {
            Id = id,
            Name = reader.ReadString(body, "name").Value,
            LeaveType = reader.ReadString(body, "leave_type").Value,
            Country = reader.ReadString(body, "country").Value,
            IsActive = reader.ReadBoolean(body, "is_active").Value,
            Steps = reader.ReadArray(body, "steps").Value?.Select((item, index) => Step(reader, item, index)).ToList(),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateDelegationCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateDelegationCommand> DelegationAsync(JsonElement body, IValidator<CreateDelegationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateDelegationCommand
        {
            DelegatorUserId = reader.ReadGuid(body, "delegator_user_id").Value,
            DelegateUserId = reader.ReadGuid(body, "delegate_user_id").Value,
            ValidFrom = reader.ReadDateOnly(body, "valid_from").Value,
            ValidTo = reader.ReadDateOnly(body, "valid_to").Value,
            Reason = reader.ReadString(body, "reason").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveHolidayCalendarCommand"/>.</summary>
    /// <param name="id">The calendar to replace, or null to create one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveHolidayCalendarCommand> HolidayCalendarAsync(Guid? id, JsonElement body, IValidator<SaveHolidayCalendarCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var holidays = reader.ReadArray(body, "holidays").Value;
        var command = new SaveHolidayCalendarCommand
        {
            Id = id,
            Code = reader.ReadString(body, "code").Value,
            Name = reader.ReadString(body, "name").Value,
            Country = reader.ReadString(body, "country").Value,
            CantonOrProvinceCode = reader.ReadString(body, "canton_or_province_code").Value,
            MunicipalityName = reader.ReadString(body, "municipality_name").Value,
            MunicipalityPatronSaintDate = reader.ReadString(body, "municipality_patron_saint_date").Value,
            MunicipalityPatronSaintName = reader.ReadString(body, "municipality_patron_saint_name").Value,
            Year = reader.ReadInt(body, "year").Value,
            SundayHolidayRule = reader.ReadString(body, "sunday_holiday_rule").Value,
            HolidaysJson = holidays is null ? null : JsonSerializer.Serialize(holidays),
            WorkingDays = reader.ReadStringList(body, "working_days").Value,
            IsActive = reader.ReadBoolean(body, "is_active").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SavePolicyCommand"/>.</summary>
    /// <param name="id">The policy to replace, or null to create one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SavePolicyCommand> PolicyAsync(Guid? id, JsonElement body, IValidator<SavePolicyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var metadata = reader.ReadObject(body, "metadata").Value;
        var command = new SavePolicyCommand
        {
            Id = id,
            Code = reader.ReadString(body, "code").Value,
            Name = reader.ReadString(body, "name").Value,
            Country = reader.ReadString(body, "country").Value,
            LeaveType = reader.ReadString(body, "leave_type").Value,
            CcnlOrContractRef = reader.ReadString(body, "ccnl_or_contract_ref").Value,
            UnitMode = reader.ReadString(body, "unit_mode").Value,
            AnnualEntitlement = reader.ReadDecimal(body, "annual_entitlement").Value,
            AnnualEntitlementUnder20 = reader.ReadDecimal(body, "annual_entitlement_under_20").Value,
            AnnualEntitlementOver50 = reader.ReadDecimal(body, "annual_entitlement_over_50").Value,
            HoursPerWorkday = reader.ReadDecimal(body, "hours_per_workday").Value,
            AccrualFrequency = reader.ReadString(body, "accrual_frequency").Value,
            ProrateByFte = reader.ReadBoolean(body, "prorate_by_fte").Value,
            ProrateHireTermination = reader.ReadBoolean(body, "prorate_hire_termination").Value,
            MinDaysWorkedInMonthForAccrual = reader.ReadInt(body, "min_days_worked_in_month_for_accrual").Value,
            MaxCarryOver = reader.ReadDecimal(body, "max_carry_over").Value,
            ExpirationMonths = reader.ReadInt(body, "expiration_months").Value,
            Inps18MonthAlertEnabled = reader.ReadBoolean(body, "inps_18_month_alert_enabled").Value,
            RequiresApproval = reader.ReadBoolean(body, "requires_approval").Value,
            RequiresMedicalCertificate = reader.ReadBoolean(body, "requires_medical_certificate").Value,
            RequiresInpsPuc = reader.ReadBoolean(body, "requires_inps_puc").Value,
            WaitingPeriodDays = reader.ReadInt(body, "waiting_period_days").Value,
            EmployerIndemnityPercent = reader.ReadDecimal(body, "employer_indemnity_percent").Value,
            InsurerIndemnityPercent = reader.ReadDecimal(body, "insurer_indemnity_percent").Value,
            InsurerIndemnityPercentTier2 = reader.ReadDecimal(body, "insurer_indemnity_percent_tier2").Value,
            ComportoMaxDays = reader.ReadInt(body, "comporto_max_days").Value,
            ComportoWindowMonths = reader.ReadInt(body, "comporto_window_months").Value,
            ChCurtailmentGraceMonths = reader.ReadInt(body, "ch_curtailment_grace_months").Value,
            ChCurtailmentEnabled = reader.ReadBoolean(body, "ch_curtailment_enabled").Value,
            Legge104MonthlyDaysLimit = reader.ReadDecimal(body, "legge_104_monthly_days_limit").Value,
            IsPaid = reader.ReadBoolean(body, "is_paid").Value,
            IsActive = reader.ReadBoolean(body, "is_active").Value,
            MetadataJson = metadata is null ? null : JsonSerializer.Serialize(metadata),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CalculateMonthlyAccrualsCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CalculateMonthlyAccrualsCommand> MonthlyAccrualsAsync(JsonElement body, IValidator<CalculateMonthlyAccrualsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CalculateMonthlyAccrualsCommand
        {
            FiscalYear = reader.ReadInt(body, "fiscal_year").Value,
            Month = reader.ReadInt(body, "month").Value,
            EmployeeId = reader.ReadGuid(body, "employee_id").Value,
            Country = reader.ReadString(body, "country").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SubmitRequestCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SubmitRequestCommand> SubmitAsync(JsonElement body, IValidator<SubmitRequestCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var metadata = reader.ReadObject(body, "metadata").Value;
        var command = new SubmitRequestCommand
        {
            EmployeeId = reader.ReadGuid(body, "employee_id").Value,
            PolicyId = reader.ReadGuid(body, "policy_id").Value,
            Country = reader.ReadString(body, "country").Value,
            LeaveType = reader.ReadString(body, "leave_type").Value,
            StartDate = reader.ReadDateOnly(body, "start_date").Value,
            EndDate = reader.ReadDateOnly(body, "end_date").Value,
            HalfDayOrHourlyDuration = reader.ReadString(body, "half_day_or_hourly_duration").Value,
            DurationUnit = reader.ReadString(body, "duration_unit").Value,
            RequestedDays = reader.ReadDecimal(body, "requested_days").Value,
            RequestedHours = reader.ReadDecimal(body, "requested_hours").Value,
            Legge104BeneficiaryRef = reader.ReadString(body, "legge_104_beneficiary_ref").Value,
            Notes = reader.ReadString(body, "notes").Value,
            MetadataJson = metadata is null ? null : JsonSerializer.Serialize(metadata),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="RegisterSickInpsCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RegisterSickInpsCommand> SickInpsAsync(JsonElement body, IValidator<RegisterSickInpsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RegisterSickInpsCommand
        {
            EmployeeId = reader.ReadGuid(body, "employee_id").Value,
            PolicyId = reader.ReadGuid(body, "policy_id").Value,
            Country = reader.ReadString(body, "country").Value,
            LeaveType = reader.ReadString(body, "leave_type").Value,
            StartDate = reader.ReadDateOnly(body, "start_date").Value,
            EndDate = reader.ReadDateOnly(body, "end_date").Value,
            HalfDayOrHourlyDuration = reader.ReadString(body, "half_day_or_hourly_duration").Value,
            RequestedDays = reader.ReadDecimal(body, "requested_days").Value,
            RequestedHours = reader.ReadDecimal(body, "requested_hours").Value,
            InpsMedicalCertificateProtocolNumber = reader.ReadString(body, "inps_medical_certificate_protocol_number").Value,
            SuvaClaimNumber = reader.ReadString(body, "suva_claim_number").Value,
            InailClaimNumber = reader.ReadString(body, "inail_claim_number").Value,
            MedicalCertificateDocId = reader.ReadGuid(body, "medical_certificate_doc_id").Value,
            CertificateIssueDate = reader.ReadDateOnly(body, "certificate_issue_date").Value,
            IsAccidentOccupational = reader.ReadBoolean(body, "is_accident_occupational").Value,
            IsFaultAbsence = reader.ReadBoolean(body, "is_fault_absence").Value,
            IsPregnancyRelated = reader.ReadBoolean(body, "is_pregnancy_related").Value,
            IjmKtgWaitingDays = reader.ReadInt(body, "ijm_ktg_waiting_days").Value,
            IpgEoAllowanceCode = reader.ReadString(body, "ipg_eo_allowance_code").Value,
            AutoApprove = reader.ReadBoolean(body, "auto_approve").Value,
            Notes = reader.ReadString(body, "notes").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the optional body of <see cref="RejectRequestCommand"/>.</summary>
    /// <param name="id">The request.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RejectRequestCommand> RejectAsync(Guid id, JsonElement body, IValidator<RejectRequestCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RejectRequestCommand { Id = id, Reason = reader.ReadString(body, "reason").Value };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the optional body of <see cref="CancelRequestCommand"/>.</summary>
    /// <param name="id">The request.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CancelRequestCommand> CancelAsync(Guid id, JsonElement body, IValidator<CancelRequestCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CancelRequestCommand { Id = id, Reason = reader.ReadString(body, "reason").Value };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="DecideApprovalStepCommand"/>.</summary>
    /// <param name="id">The request.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<DecideApprovalStepCommand> DecisionAsync(Guid id, JsonElement body, IValidator<DecideApprovalStepCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new DecideApprovalStepCommand
        {
            Id = id,
            Decision = reader.ReadString(body, "decision").Value,
            Comment = reader.ReadString(body, "comment").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpsertStaffingThresholdCommand"/>.</summary>
    /// <param name="departmentId">The department.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpsertStaffingThresholdCommand> StaffingThresholdAsync(Guid departmentId, JsonElement body, IValidator<UpsertStaffingThresholdCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpsertStaffingThresholdCommand
        {
            DepartmentId = departmentId,
            MinPresentCount = reader.ReadInt(body, "min_present_count").Value,
            MinPresentPercent = reader.ReadDecimal(body, "min_present_percent").Value,
            EnforceHardBlock = reader.ReadBoolean(body, "enforce_hard_block").Value,
            EffectiveFrom = reader.ReadDateOnly(body, "effective_from").Value,
            EffectiveTo = reader.ReadDateOnly(body, "effective_to").Value,
            Notes = reader.ReadString(body, "notes").Value,
            IsActive = reader.ReadBoolean(body, "is_active").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static LmChainStepInput Step(JsonFieldReader reader, JsonElement item, int index)
    {
        var path = string.Create(CultureInfo.InvariantCulture, $"steps.{index}");
        return new LmChainStepInput
        {
            ApproverKind = reader.ReadString(item, "approver_kind", path + ".approver_kind").Value,
            ApproverRole = reader.ReadString(item, "approver_role", path + ".approver_role").Value,
            ApproverUserId = reader.ReadGuid(item, "approver_user_id", path + ".approver_user_id").Value,
            Label = reader.ReadString(item, "label", path + ".label").Value,
        };
    }
}
