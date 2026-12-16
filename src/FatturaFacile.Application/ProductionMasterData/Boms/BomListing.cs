// <copyright file="BomListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Manufacturing;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>The grid columns.</summary>
public static class BomListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<BillOfMaterials> Columns { get; } = new GridColumnMap<BillOfMaterials>()
        .Add("id", x => x.Id)
        .Add("bom_number", x => x.BomNumber)
        .Add("name", x => x.Name)
        .Add("revision", x => x.Revision)
        .Add("version", x => x.Version)
        .Add("bom_type", x => x.BomType)
        .Add("status", x => x.Status)
        .Add("effective_from", x => x.EffectiveFrom)
        .Add("effective_to", x => x.EffectiveTo)
        .Add("mfg_item_id", x => x.ItemId);
}
