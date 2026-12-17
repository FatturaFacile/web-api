// <copyright file="InspectionListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Quality;

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>The grid columns of the inspections.</summary>
public static class InspectionListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<QualityInspection> Columns { get; } = new GridColumnMap<QualityInspection>()
        .Add("id", x => x.Id)
        .Add("number", x => x.Number)
        .Add("status", x => x.Status)
        .Add("result", x => x.Result)
        .Add("trigger_stage", x => x.TriggerStage)
        .Add("lot_code", x => x.LotCode)
        .Add("source_reference", x => x.SourceReference)
        .Add("created_at", x => x.CreatedAt)
        .Add("completed_at", x => x.CompletedAt);
}
