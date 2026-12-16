// <copyright file="CostCenterListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Controlling;

namespace FatturaFacile.Application.Controlling.CostCenters;

/// <summary>The columns of the list of cost centers the grid can sort, filter and group by.</summary>
public static class CostCenterListing
{
    /// <summary>Gets the columns of the list.</summary>
    public static GridColumnMap<ControllingCostCenter> Columns { get; } = new GridColumnMap<ControllingCostCenter>()
        .Add("id", c => c.Id)
        .Add("code", c => c.Code)
        .Add("name", c => c.Name)
        .Add("center_type", c => c.CenterType)
        .Add("is_active", c => c.IsActive)
        .Add("valid_from", c => c.ValidFrom)
        .Add("valid_to", c => c.ValidTo)
        .Add("parent_id", c => c.ParentId);
}
