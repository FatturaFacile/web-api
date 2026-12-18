// <copyright file="AttListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.Attendance;

/// <summary>The columns of the listings.</summary>
public static class AttListing
{
    /// <summary>Gets the columns of the geofence sites.</summary>
    public static GridColumnMap<AttGeofenceSite> Sites { get; } = new GridColumnMap<AttGeofenceSite>()
        .Add("id", x => x.Id)
        .Add("name", x => x.Name)
        .Add("code", x => x.Code)
        .Add("country_code", x => x.CountryCode)
        .Add("radius_meters", x => x.RadiusMeters)
        .Add("is_active", x => x.IsActive)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the postings of the time bank.</summary>
    public static GridColumnMap<AttTimeBankTransaction> Postings { get; } = new GridColumnMap<AttTimeBankTransaction>()
        .Add("id", x => x.Id)
        .Add("bucket", x => x.Bucket)
        .Add("type", x => x.Type)
        .Add("minutes", x => x.Minutes)
        .Add("effective_date", x => x.EffectiveDate)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the correction requests.</summary>
    public static GridColumnMap<AttCorrection> Corrections { get; } = new GridColumnMap<AttCorrection>()
        .Add("id", x => x.Id)
        .Add("employee_id", x => x.UserId)
        .Add("work_date", x => x.WorkDate)
        .Add("status", x => x.Status)
        .Add("reason_code", x => x.ReasonCode)
        .Add("requested_event_type", x => x.RequestedEventType)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the working time profiles of the employees.</summary>
    public static GridColumnMap<TimeProfile> Profiles { get; } = new GridColumnMap<TimeProfile>()
        .Add("id", x => x.Id)
        .Add("employee_id", x => x.UserId)
        .Add("jurisdiction", x => x.Jurisdiction)
        .Add("mode", x => x.Mode)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the audit log.</summary>
    public static GridColumnMap<TimeAuditRecord> AuditLogs { get; } = new GridColumnMap<TimeAuditRecord>()
        .Add("id", x => x.Id)
        .Add("employee_id", x => x.UserId)
        .Add("time_entry_id", x => x.EntityId)
        .Add("entity_type", x => x.EntityType)
        .Add("action", x => x.Action)
        .Add("performed_at", x => x.OccurredAt);
}
