// <copyright file="HrTimeRulesPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.HumanResources.TimeRules;
using FluentValidation;

namespace FatturaFacile.Api.HumanResources;

/// <summary>Reads the request bodies of the overtime rules, monthly closings, badges and schedule groups.</summary>
public static class HrTimeRulesPayload
{
    /// <summary>Reads the body of <see cref="CreateOvertimeRuleCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateOvertimeRuleCommand> RuleAsync(JsonElement body, IValidator<CreateOvertimeRuleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateOvertimeRuleCommand
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Basis = reader.ReadString(body, "basis"),
            ThresholdMinutes = reader.ReadInt(body, "threshold_minutes"),
            PremiumPercent = reader.ReadDecimal(body, "premium_percent"),
            WageTypeCode = reader.ReadString(body, "wage_type_code"),
            Priority = reader.ReadInt(body, "priority"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            SourceReference = reader.ReadString(body, "source_reference"),
            TimeBankEligible = reader.ReadBoolean(body, "time_bank_eligible"),
            TimeBankCreditPercent = reader.ReadDecimal(body, "time_bank_credit_percent"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdateOvertimeRuleCommand"/>.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateOvertimeRuleCommand> RuleChangeAsync(Guid id, JsonElement body, IValidator<UpdateOvertimeRuleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateOvertimeRuleCommand
        {
            Id = id,
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Basis = reader.ReadString(body, "basis"),
            ThresholdMinutes = reader.ReadInt(body, "threshold_minutes"),
            PremiumPercent = reader.ReadDecimal(body, "premium_percent"),
            WageTypeCode = reader.ReadString(body, "wage_type_code"),
            Priority = reader.ReadInt(body, "priority"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            SourceReference = reader.ReadString(body, "source_reference"),
            TimeBankEligible = reader.ReadBoolean(body, "time_bank_eligible"),
            TimeBankCreditPercent = reader.ReadDecimal(body, "time_bank_credit_percent"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CloseTimePeriodCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CloseTimePeriodCommand> ClosingAsync(JsonElement body, IValidator<CloseTimePeriodCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CloseTimePeriodCommand
        {
            Year = reader.ReadInt(body, "year"),
            Month = reader.ReadInt(body, "month"),
            TransferToPayroll = reader.ReadBoolean(body, "transfer_to_payroll"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="ReopenTimeClosingCommand"/>.</summary>
    /// <param name="id">The closing.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReopenTimeClosingCommand> ReopenAsync(Guid id, JsonElement body, IValidator<ReopenTimeClosingCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ReopenTimeClosingCommand { Id = id, Reason = reader.ReadString(body, "reason") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateTimeBadgeCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateTimeBadgeCommand> BadgeAsync(JsonElement body, IValidator<CreateTimeBadgeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateTimeBadgeCommand
        {
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            BadgeCode = reader.ReadString(body, "badge_code"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateScheduleGroupCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateScheduleGroupCommand> GroupAsync(JsonElement body, IValidator<CreateScheduleGroupCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateScheduleGroupCommand { Name = reader.ReadString(body, "name"), IsActive = reader.ReadBoolean(body, "is_active") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="AddScheduleGroupRuleCommand"/>.</summary>
    /// <param name="groupId">The group.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AddScheduleGroupRuleCommand> GroupRuleAsync(Guid groupId, JsonElement body, IValidator<AddScheduleGroupRuleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AddScheduleGroupRuleCommand
        {
            GroupId = groupId,
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ToleranceBeforeMinutes = reader.ReadInt(body, "tolerance_before_minutes"),
            ToleranceAfterMinutes = reader.ReadInt(body, "tolerance_after_minutes"),
            RoundingMinutes = reader.ReadInt(body, "rounding_minutes"),
            RoundingMode = reader.ReadString(body, "rounding_mode"),
            NightAllowancePercent = reader.ReadDecimal(body, "night_allowance_percent"),
            SundayAllowancePercent = reader.ReadDecimal(body, "sunday_allowance_percent"),
            HolidayAllowancePercent = reader.ReadDecimal(body, "holiday_allowance_percent"),
            DailyAllowanceAmount = reader.ReadDecimal(body, "daily_allowance_amount"),
            DailyAllowanceMinimumMinutes = reader.ReadInt(body, "daily_allowance_minimum_minutes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="AddScheduleGroupMemberCommand"/>.</summary>
    /// <param name="groupId">The group.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AddScheduleGroupMemberCommand> MemberAsync(Guid groupId, JsonElement body, IValidator<AddScheduleGroupMemberCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AddScheduleGroupMemberCommand
        {
            GroupId = groupId,
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
