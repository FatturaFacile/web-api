// <copyright file="CenterListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AnalyticalAccounting;

namespace FatturaFacile.Application.AnalyticalAccounting.Centers;

/// <summary>The columns of the list of centers the grid can sort, filter and group by.</summary>
public static class CenterListing
{
    /// <summary>Gets the columns of the list.</summary>
    public static GridColumnMap<AnalyticalCenter> Columns { get; } = new GridColumnMap<AnalyticalCenter>()
        .Add("id", c => c.Id)
        .Add("parent_id", c => c.ParentId)
        .Add("code", c => c.Code)
        .Add("name", c => c.Name)
        .Add("center_type", c => c.CenterType)
        .Add("category", c => c.Category)
        .Add("depth", c => c.Depth)
        .Add("manager_name", c => c.ManagerName)
        .Add("is_active", c => c.IsActive)
        .Add("valid_from", c => c.ValidFrom)
        .Add("valid_to", c => c.ValidTo);
}
