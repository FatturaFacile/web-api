// <copyright file="ControlPlanListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Quality;

namespace FatturaFacile.Application.Quality.ControlPlans;

/// <summary>The grid columns of the control plans.</summary>
public static class ControlPlanListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<QualityControlPlan> Columns { get; } = new GridColumnMap<QualityControlPlan>()
        .Add("id", x => x.Id)
        .Add("code", x => x.Code)
        .Add("name", x => x.Name)
        .Add("version", x => x.Version)
        .Add("trigger_stage", x => x.TriggerStage)
        .Add("sampling_method", x => x.SamplingMethod)
        .Add("is_active", x => x.IsActive)
        .Add("created_at", x => x.CreatedAt);
}
