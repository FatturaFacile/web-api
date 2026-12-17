// <copyright file="InspectionListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.QualityMaintenance;

namespace FatturaFacile.Application.QualityMaintenance.Inspections;

/// <summary>The grid columns of inspections.</summary>
public static class InspectionListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<QmcInspection> Columns { get; } = new GridColumnMap<QmcInspection>()
        .Add("id", x => x.Id)
        .Add("number", x => x.Number)
        .Add("status", x => x.Status)
        .Add("type", x => x.Type)
        .Add("plan_id", x => x.PlanId)
        .Add("lot_number", x => x.LotNumber)
        .Add("serial_number", x => x.SerialNumber)
        .Add("created_at", x => x.CreatedAt);
}
