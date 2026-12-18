// <copyright file="ClockSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>Where a clock event came from.</summary>
public static class ClockSources
{
    /// <summary>A badge reader.</summary>
    public const string Badge = "badge";

    /// <summary>A terminal.</summary>
    public const string Terminal = "terminal";

    /// <summary>The web application.</summary>
    public const string Web = "web";

    /// <summary>The mobile application.</summary>
    public const string Mobile = "mobile";

    /// <summary>A spreadsheet import.</summary>
    public const string Spreadsheet = "spreadsheet";

    /// <summary>A paper sheet typed in later.</summary>
    public const string Paper = "paper";

    /// <summary>Entered or corrected by a manager.</summary>
    public const string Manual = "manual";

    /// <summary>Gets every source.</summary>
    public static IReadOnlyList<string> All { get; } = [Badge, Terminal, Web, Mobile, Spreadsheet, Paper, Manual];
}
