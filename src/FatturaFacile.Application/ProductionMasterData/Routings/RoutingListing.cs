// <copyright file="RoutingListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Manufacturing;

namespace FatturaFacile.Application.ProductionMasterData.Routings;

/// <summary>The columns of the routing list.</summary>
public static class RoutingListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<ManufacturingRouting> Columns { get; } = new GridColumnMap<ManufacturingRouting>()
        .Add("id", x => x.Id)
        .Add("routing_number", x => x.RoutingNumber)
        .Add("name", x => x.Name)
        .Add("revision", x => x.Revision)
        .Add("status", x => x.Status)
        .Add("is_default", x => x.IsDefault)
        .Add("effective_from", x => x.EffectiveFrom)
        .Add("effective_to", x => x.EffectiveTo)
        .Add("mfg_item_id", x => x.ItemId);
}
