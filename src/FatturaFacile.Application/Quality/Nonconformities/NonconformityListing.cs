// <copyright file="NonconformityListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Quality;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>The columns of the non-conformity list.</summary>
public static class NonconformityListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<QualityNonconformity> Columns { get; } = new GridColumnMap<QualityNonconformity>()
        .Add("id", x => x.Id)
        .Add("number", x => x.Number)
        .Add("title", x => x.Title)
        .Add("source", x => x.Source)
        .Add("severity", x => x.Severity)
        .Add("status", x => x.Status)
        .Add("priority", x => x.Priority)
        .Add("department", x => x.Department)
        .Add("lot_number", x => x.LotNumber)
        .Add("detected_at", x => x.DetectedAt)
        .Add("due_date", x => x.DueDate)
        .Add("owner_id", x => x.OwnerId);
}
