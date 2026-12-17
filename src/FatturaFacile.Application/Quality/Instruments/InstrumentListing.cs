// <copyright file="InstrumentListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Quality;

namespace FatturaFacile.Application.Quality.Instruments;

/// <summary>The grid columns of instruments.</summary>
public static class InstrumentListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<QualityInstrument> Columns { get; } = new GridColumnMap<QualityInstrument>()
        .Add("id", x => x.Id)
        .Add("code", x => x.Code)
        .Add("name", x => x.Name)
        .Add("status", x => x.Status)
        .Add("location", x => x.Location)
        .Add("serial_number", x => x.SerialNumber)
        .Add("last_calibrated_on", x => x.LastCalibratedOn)
        .Add("next_due_on", x => x.NextDueOn);
}
