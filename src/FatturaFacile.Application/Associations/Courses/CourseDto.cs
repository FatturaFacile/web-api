// <copyright file="CourseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>A course or an event.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Kind">recurring, event or big_event.</param>
/// <param name="Code">The code.</param>
/// <param name="Title">The title.</param>
/// <param name="Description">The description.</param>
/// <param name="Location">The location.</param>
/// <param name="YearId">The associative year.</param>
/// <param name="DisciplineId">The discipline.</param>
/// <param name="DepartmentId">The department.</param>
/// <param name="ResourceId">The resource.</param>
/// <param name="AccessAreaId">The access area.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="FeePlanId">The fee plan.</param>
/// <param name="StartsOn">The first day.</param>
/// <param name="EndsOn">The last day.</param>
/// <param name="Capacity">The places.</param>
/// <param name="WaitlistEnabled">Whether a full course has a waiting list.</param>
/// <param name="AutoCloseWhenFull">Whether registrations close when full.</param>
/// <param name="RegistrationsOpen">Whether registrations are open.</param>
/// <param name="RequiredCertificate">The medical certificate needed.</param>
/// <param name="Status">active, cancelled or ended.</param>
public record CourseDto(
    Guid Id,
    string Kind,
    string? Code,
    string Title,
    string? Description,
    string? Location,
    Guid? YearId,
    Guid? DisciplineId,
    Guid? DepartmentId,
    Guid? ResourceId,
    Guid? AccessAreaId,
    Guid? CostCenterId,
    Guid? FeePlanId,
    DateOnly StartsOn,
    DateOnly? EndsOn,
    int? Capacity,
    bool WaitlistEnabled,
    bool AutoCloseWhenFull,
    bool RegistrationsOpen,
    string? RequiredCertificate,
    string Status);
