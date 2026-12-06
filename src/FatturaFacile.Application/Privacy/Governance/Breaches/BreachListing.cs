// <copyright file="BreachListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Privacy;

namespace FatturaFacile.Application.Privacy.Governance.Breaches;

/// <summary>
/// Listing rules of the data breach incidents: the grid columns.
/// </summary>
public static class BreachListing
{
    /// <summary>
    /// Gets the grid columns (the stored attributes).
    /// </summary>
    public static GridColumnMap<DataBreachIncident> Columns { get; } = new GridColumnMap<DataBreachIncident>()
        .Add("id", i => i.Id)
        .Add("incident_code", i => i.IncidentCode)
        .Add("title", i => i.Title)
        .Add("detected_at", i => i.DetectedAt)
        .Add("notification_deadline_72h", i => i.NotificationDeadline72h)
        .Add("jurisdiction", i => i.Jurisdiction)
        .Add("severity", i => i.Severity)
        .Add("risk_to_rights_and_freedoms", i => i.RiskToRightsAndFreedoms)
        .Add("affected_subjects_count", i => i.AffectedSubjectsCount)
        .Add("authority_notified_at", i => i.AuthorityNotifiedAt)
        .Add("authority_reference_number", i => i.AuthorityReferenceNumber)
        .Add("subjects_notified_at", i => i.SubjectsNotifiedAt)
        .Add("status", i => i.Status)
        .Add("created_at", i => i.CreatedAt)
        .Add("updated_at", i => i.UpdatedAt);
}
