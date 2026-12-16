// <copyright file="MeterReadingColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AssetManagement;

namespace FatturaFacile.Application.AssetManagement.Meters;

/// <summary>The grid columns of the meter readings.</summary>
public static class MeterReadingColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<AssetMeterReading> Map { get; } = new GridColumnMap<AssetMeterReading>()
        .Add("id", r => r.Id)
        .Add("meter_code", r => r.MeterCode)
        .Add("reading_value", r => r.ReadingValue)
        .Add("read_at", r => r.ReadAt)
        .Add("source", r => r.Source)
        .Add("notes", r => r.Notes);
}
