// <copyright file="RopaListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Privacy;

namespace FatturaFacile.Application.Privacy.Governance.Ropa;

/// <summary>
/// Listing rules of the processing activities: the grid columns.
/// </summary>
public static class RopaListing
{
    /// <summary>
    /// Gets the grid columns (the stored attributes).
    /// </summary>
    public static GridColumnMap<RopaRecord> Columns { get; } = new GridColumnMap<RopaRecord>()
        .Add("id", r => r.Id)
        .Add("activity_code", r => r.ActivityCode)
        .Add("activity_name", r => r.ActivityName)
        .Add("legal_basis", r => r.LegalBasis)
        .Add("retention_period_months", r => r.RetentionPeriodMonths)
        .Add("is_active", r => r.IsActive)
        .Add("created_at", r => r.CreatedAt);
}
