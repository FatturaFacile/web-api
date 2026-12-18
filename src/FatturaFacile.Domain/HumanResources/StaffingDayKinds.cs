// <copyright file="StaffingDayKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The kinds of day a staffing need applies to.</summary>
public static class StaffingDayKinds
{
    /// <summary>Monday to Friday that are not public holidays.</summary>
    public const string Weekday = "weekday";

    /// <summary>Saturday and Sunday that are not public holidays.</summary>
    public const string Weekend = "weekend";

    /// <summary>A public holiday of the canton.</summary>
    public const string Holiday = "holiday";

    /// <summary>Gets every kind.</summary>
    public static IReadOnlyList<string> All { get; } = [Weekday, Weekend, Holiday];
}
