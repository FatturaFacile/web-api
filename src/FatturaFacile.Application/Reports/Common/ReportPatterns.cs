// <copyright file="ReportPatterns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Reports.Common;

/// <summary>
/// The text formats the report requests accept.
/// </summary>
public static class ReportPatterns
{
    /// <summary>A time of day, "HH:mm".</summary>
    public const string TimeOfDay = "^([01]\\d|2[0-3]):[0-5]\\d$";

    /// <summary>A color, "#rrggbb".</summary>
    public const string HexColor = "^#[0-9A-Fa-f]{6}$";
}
