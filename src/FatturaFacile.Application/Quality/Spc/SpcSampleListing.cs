// <copyright file="SpcSampleListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Quality;

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>The grid columns of SPC samples.</summary>
public static class SpcSampleListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<QualitySpcSample> Columns { get; } = new GridColumnMap<QualitySpcSample>()
        .Add("id", x => x.Id)
        .Add("sampled_at", x => x.SampledAt)
        .Add("lot", x => x.Lot);
}
