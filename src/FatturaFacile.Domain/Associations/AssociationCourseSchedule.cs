// <copyright file="AssociationCourseSchedule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// Recurrence rule for a course ("assoc_course_schedules").
/// </summary>
public sealed class AssociationCourseSchedule : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Daily recurrence pattern.</summary>
    public const string DailyPattern = "daily";

    /// <summary>Weekly recurrence pattern on <see cref="Weekday"/> (ISO 1=Monday..7=Sunday).</summary>
    public const string WeekdayPattern = "weekday";

    /// <summary>Single-date occurrence pattern on <see cref="OnDate"/>.</summary>
    public const string DatePattern = "date";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the course identifier.</summary>
    public Guid CourseId { get; set; }

    /// <summary>Gets or sets the schedule pattern ("daily", "weekday", or "date").</summary>
    public string Pattern { get; set; } = WeekdayPattern;

    /// <summary>Gets or sets the ISO day of week (1=Monday..7=Sunday) for weekday patterns.</summary>
    public int? Weekday { get; set; }

    /// <summary>Gets or sets the specific date for single-date patterns.</summary>
    public DateOnly? OnDate { get; set; }

    /// <summary>Gets or sets the lesson start time.</summary>
    public TimeOnly StartsAt { get; set; }

    /// <summary>Gets or sets the lesson end time.</summary>
    public TimeOnly EndsAt { get; set; }

    /// <summary>Gets or sets the optional resource override identifier.</summary>
    public Guid? ResourceId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
