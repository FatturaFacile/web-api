// <copyright file="DataExportPeriods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DataExport;

/// <summary>The period a scheduled export covers.</summary>
public static class DataExportPeriods
{
    /// <summary>Everything.</summary>
    public const string Everything = "all";

    /// <summary>The month before the run.</summary>
    public const string PreviousMonth = "previous_month";

    /// <summary>From the start of the year to the run.</summary>
    public const string YearToDate = "year_to_date";

    /// <summary>Gets every period.</summary>
    public static IReadOnlyList<string> All { get; } = [Everything, PreviousMonth, YearToDate];
}
