// <copyright file="EngineeringChangeListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Manufacturing;

namespace FatturaFacile.Application.ProductionMasterData.EngineeringChanges;

/// <summary>The grid columns of engineering changes.</summary>
public static class EngineeringChangeListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<ManufacturingEngineeringChange> Columns { get; } = new GridColumnMap<ManufacturingEngineeringChange>()
        .Add("id", x => x.Id)
        .Add("eco_number", x => x.EcoNumber)
        .Add("title", x => x.Title)
        .Add("status", x => x.Status)
        .Add("change_type", x => x.ChangeType)
        .Add("effective_date", x => x.EffectiveDate)
        .Add("bom_id", x => x.BomId);
}
