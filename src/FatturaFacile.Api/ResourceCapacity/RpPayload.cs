// <copyright file="RpPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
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
}
