// <copyright file="ShiftListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>The columns of the lists of the shift planning a grid can sort and filter by.</summary>
public static class ShiftListing
{
    /// <summary>Gets the columns of the shift types.</summary>
    public static GridColumnMap<ShiftType> Types { get; } = new GridColumnMap<ShiftType>()
        .Add("id", x => x.Id)
        .Add("code", x => x.Code)
        .Add("name", x => x.Name)
        .Add("category", x => x.Category)
        .Add("is_active", x => x.IsActive);

    /// <summary>Gets the columns of the shift sequences.</summary>
    public static GridColumnMap<ShiftSequence> Sequences { get; } = new GridColumnMap<ShiftSequence>()
        .Add("id", x => x.Id)
        .Add("name", x => x.Name)
        .Add("pattern", x => x.Pattern)
        .Add("is_active", x => x.IsActive);
}
