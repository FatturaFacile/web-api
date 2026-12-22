// <copyright file="PortalServiceReportListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Portal;

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Grid column mappings for customer portal service reports.
/// </summary>
public static class PortalServiceReportListing
{
    /// <summary>Gets the grid columns for portal service reports.</summary>
    public static GridColumnMap<PortalServiceReport> Columns { get; } = new GridColumnMap<PortalServiceReport>()
        .Add("id", r => r.Id)
        .Add("report_number", r => r.ReportNumber)
        .Add("report_date", r => r.ReportDate)
        .Add("status", r => r.Status)
        .Add("total_hours", r => r.TotalHours)
        .Add("signed_at", r => r.SignedAt)
        .Add("created_at", r => r.CreatedAt);
}
