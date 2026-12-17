// <copyright file="AuditListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Quality;

namespace FatturaFacile.Application.Quality.Audits;

/// <summary>The grid columns of the audits.</summary>
public static class AuditListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<QualityAudit> Columns { get; } = new GridColumnMap<QualityAudit>()
        .Add("id", x => x.Id)
        .Add("number", x => x.Number)
        .Add("title", x => x.Title)
        .Add("audit_type", x => x.AuditType)
        .Add("status", x => x.Status)
        .Add("planned_date", x => x.PlannedDate)
        .Add("performed_date", x => x.PerformedDate)
        .Add("lead_auditor_id", x => x.LeadAuditorId);
}
