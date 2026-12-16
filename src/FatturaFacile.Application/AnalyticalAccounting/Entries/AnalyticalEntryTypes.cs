// <copyright file="AnalyticalEntryTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Entries;

/// <summary>The entry types of the analytical ledger (Laravel enum "EntryType") the API writes or tells apart.</summary>
public static class AnalyticalEntryTypes
{
    /// <summary>A manual adjustment posted through the API.</summary>
    public const string ManualAdjustment = "MANUAL_ADJUSTMENT";

    /// <summary>The compensating entry of a reversal.</summary>
    public const string Reversal = "REVERSAL";

    /// <summary>An entry written by an apportionment run; it is reversed together with the run.</summary>
    public const string StepDownApportionment = "STEP_DOWN_APPORTIONMENT";

    /// <summary>The source type of the entries posted through the API.</summary>
    public const string ManualSource = "manual";
}
