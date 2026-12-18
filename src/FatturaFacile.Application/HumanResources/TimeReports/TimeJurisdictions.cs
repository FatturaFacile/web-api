// <copyright file="TimeJurisdictions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>The jurisdictions whose working time rules are checked.</summary>
public static class TimeJurisdictions
{
    /// <summary>Italy (D.Lgs. 66/2003).</summary>
    public const string Italy = "IT";

    /// <summary>Switzerland (LL, OLL 1).</summary>
    public const string Switzerland = "CH";

    /// <summary>Gets every jurisdiction.</summary>
    public static IReadOnlyList<string> All { get; } = [Italy, Switzerland];
}
