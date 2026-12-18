// <copyright file="RpPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ResourceCapacity;
using FluentValidation;

namespace FatturaFacile.Api.ResourceCapacity;

/// <summary>Reads the bodies of the resource planning requests.</summary>
public static class RpPayload
{
    /// <summary>Reads a skill to create.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateRpSkillCommand> CreateSkillAsync(JsonElement body, IValidator<CreateRpSkillCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateRpSkillCommand
        {
            Category = reader.ReadString(body, "category"),
            SkillName = reader.ReadString(body, "skill_name"),
            RequiresCertification = reader.ReadBoolean(body, "requires_certification"),
            CertificationCode = reader.ReadString(body, "certification_code"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the changes of a skill.</summary>
    /// <param name="id">The skill.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateRpSkillCommand> UpdateSkillAsync(Guid id, JsonElement body, IValidator<UpdateRpSkillCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateRpSkillCommand
        {
            Id = id,
            Category = reader.ReadString(body, "category"),
            SkillName = reader.ReadString(body, "skill_name"),
            RequiresCertification = reader.ReadBoolean(body, "requires_certification"),
            CertificationCode = reader.ReadString(body, "certification_code"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a skill profile to record.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateRpProfileCommand> CreateProfileAsync(JsonElement body, IValidator<CreateRpProfileCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateRpProfileCommand
        {
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            SkillId = reader.ReadGuid(body, "skill_id"),
            ProficiencyLevel = reader.ReadInt(body, "proficiency_level"),
            ValidUntilDate = reader.ReadDateOnly(body, "valid_until_date"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the changes of a skill profile.</summary>
    /// <param name="id">The profile.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateRpProfileCommand> UpdateProfileAsync(Guid id, JsonElement body, IValidator<UpdateRpProfileCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateRpProfileCommand
        {
            Id = id,
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            SkillId = reader.ReadGuid(body, "skill_id"),
            ProficiencyLevel = reader.ReadInt(body, "proficiency_level"),
            ValidUntilDate = reader.ReadDateOnly(body, "valid_until_date"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a utilization target.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SetRpTargetCommand> TargetAsync(JsonElement body, IValidator<SetRpTargetCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SetRpTargetCommand
        {
            DepartmentId = reader.ReadGuid(body, "department_id"),
            CostCenterId = reader.ReadGuid(body, "cost_center_id"),
            TargetPercent = reader.ReadDecimal(body, "target_percent"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a local holiday.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateRpLocalHolidayCommand> LocalHolidayAsync(JsonElement body, IValidator<CreateRpLocalHolidayCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateRpLocalHolidayCommand
        {
            Country = reader.ReadString(body, "country"),
            RegionCode = reader.ReadString(body, "region_code"),
            Municipality = reader.ReadString(body, "municipality"),
            Month = reader.ReadInt(body, "month"),
            Day = reader.ReadInt(body, "day"),
            Year = reader.ReadInt(body, "year"),
            Name = reader.ReadString(body, "name"),
            DayFraction = reader.ReadDecimal(body, "day_fraction"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads an allocation to create.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateRpAllocationCommand> CreateAllocationAsync(JsonElement body, IValidator<CreateRpAllocationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateRpAllocationCommand
        {
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            BookingType = reader.ReadString(body, "booking_type"),
            ProjectId = reader.ReadGuid(body, "project_id"),
            WbsNodeId = reader.ReadGuid(body, "wbs_node_id"),
            RoleId = reader.ReadGuid(body, "role_id"),
            CrmOpportunityId = reader.ReadGuid(body, "crm_opportunity_id"),
            StartDate = reader.ReadDateOnly(body, "start_date"),
            EndDate = reader.ReadDateOnly(body, "end_date"),
            AllocatedHoursPerDay = reader.ReadDecimal(body, "allocated_hours_per_day"),
            IsBillable = reader.ReadBoolean(body, "is_billable"),
            Notes = reader.ReadString(body, "notes"),
            AllowOverload = reader.ReadBoolean(body, "allow_overload"),
            RequiredSkillIds = reader.ReadStringList(body, "required_skill_ids"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the project of a booking to commit.</summary>
    /// <param name="id">The allocation.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ConvertRpAllocationCommand> ConvertAsync(Guid id, JsonElement body, IValidator<ConvertRpAllocationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ConvertRpAllocationCommand
        {
            Id = id,
            ProjectId = reader.ReadGuid(body, "project_id"),
            WbsNodeId = reader.ReadGuid(body, "wbs_node_id"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads how to rebalance an allocation.</summary>
    /// <param name="id">The allocation.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RebalanceRpAllocationCommand> RebalanceAsync(Guid id, JsonElement body, IValidator<RebalanceRpAllocationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RebalanceRpAllocationCommand
        {
            Id = id,
            Strategy = reader.ReadString(body, "strategy"),
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            StartDate = reader.ReadDateOnly(body, "start_date"),
            EndDate = reader.ReadDateOnly(body, "end_date"),
            SplitDate = reader.ReadDateOnly(body, "split_date"),
            ShiftDays = reader.ReadInt(body, "shift_days"),
            AllocatedHoursPerDay = reader.ReadDecimal(body, "allocated_hours_per_day"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a candidate search.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<SearchRpCandidatesQuery> CandidatesAsync(JsonElement body, IValidator<SearchRpCandidatesQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var requirements = reader.ReadArray(body, "requirements");
        var query = new SearchRpCandidatesQuery
        {
            StartDate = reader.ReadDateOnly(body, "start_date"),
            EndDate = reader.ReadDateOnly(body, "end_date"),
            AllocatedHoursPerDay = reader.ReadDecimal(body, "allocated_hours_per_day"),
            Requirements = requirements.HasValue
                ? new Optional<IReadOnlyList<RpRequirementInput>?>(requirements.Value?.Select((item, index) => new RpRequirementInput(
                    reader.ReadGuid(item, "skill_id", Path(index, "skill_id")),
                    reader.ReadInt(item, "min_level", Path(index, "min_level")))).ToList())
                : default,
            ProjectId = reader.ReadGuid(body, "project_id"),
            WbsNodeId = reader.ReadGuid(body, "wbs_node_id"),
            DepartmentId = reader.ReadGuid(body, "department_id"),
            RequireValidCertificates = reader.ReadBoolean(body, "require_valid_certificates"),
            IncludeIneligible = reader.ReadBoolean(body, "include_ineligible"),
            Limit = reader.ReadInt(body, "limit"),
        };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads a snapshot recalculation.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecalculateRpSnapshotsCommand> RecalculateAsync(JsonElement body, IValidator<RecalculateRpSnapshotsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecalculateRpSnapshotsCommand
        {
            From = reader.ReadDateOnly(body, "from"),
            To = reader.ReadDateOnly(body, "to"),
            EmployeeId = reader.ReadGuid(body, "employee_id"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static string Path(int index, string field) => string.Create(CultureInfo.InvariantCulture, $"requirements.{index}.{field}");
}
