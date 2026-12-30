// <copyright file="DueCalendarDirections.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics;

/// <summary>Whether money is to be collected or paid.</summary>
public static class DueCalendarDirections
{
    /// <summary>To collect.</summary>
    public const string In = "in";

    /// <summary>To pay.</summary>
    public const string Out = "out";
}
