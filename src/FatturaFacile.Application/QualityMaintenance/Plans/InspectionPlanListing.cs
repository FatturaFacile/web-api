// <copyright file="InspectionPlanListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.QualityMaintenance;

namespace FatturaFacile.Application.QualityMaintenance.Plans;

/// <summary>The grid columns of inspection plans.</summary>
public static class InspectionPlanListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<QmcInspectionPlan> Columns { get; } = new GridColumnMap<QmcInspectionPlan>()
        .Add("id", x => x.Id)
        .Add("code", x => x.Code)
        .Add("name", x => x.Name)
        .Add("revision", x => x.Revision)
        .Add("status", x => x.Status)
        .Add("scope", x => x.Scope)
        .Add("sampling_method", x => x.SamplingMethod)
        .Add("is_active", x => x.IsActive)
        .Add("item_id", x => x.ItemId)
        .Add("created_at", x => x.CreatedAt);
}
