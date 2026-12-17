// <copyright file="SpcCharacteristicListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Quality;

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>The grid columns of SPC characteristics.</summary>
public static class SpcCharacteristicListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<QualitySpcCharacteristic> Columns { get; } = new GridColumnMap<QualitySpcCharacteristic>()
        .Add("id", x => x.Id)
        .Add("code", x => x.Code)
        .Add("name", x => x.Name)
        .Add("status", x => x.Status)
        .Add("subgroup_size", x => x.SubgroupSize);
}
