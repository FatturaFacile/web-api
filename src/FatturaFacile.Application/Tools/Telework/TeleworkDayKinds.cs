// <copyright file="TeleworkDayKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Telework;

/// <summary>How a calendar day is spent.</summary>
public static class TeleworkDayKinds
{
    /// <summary>A full day of telework.</summary>
    public const string Home = "home";

    /// <summary>Half a day of telework.</summary>
    public const string Half = "half";

    /// <summary>A day at the workplace in Switzerland.</summary>
    public const string Office = "office";

    /// <summary>A business day without return home.</summary>
    public const string Trip = "trip";

    /// <summary>An absence: holiday, sickness or leave.</summary>
    public const string Off = "off";

    /// <summary>Not a working day; only ever a default.</summary>
    public const string None = "none";

    private static readonly string[] Entries = [Home, Half, Office, Trip, Off];

    /// <summary>Gets a value indicating whether a kind may be entered for a day.</summary>
    /// <param name="kind">The kind.</param>
    /// <returns><see langword="true"/> for every kind but <see cref="None"/>.</returns>
    public static bool IsEntry(string? kind) => Entries.Contains(kind, StringComparer.Ordinal);
}
