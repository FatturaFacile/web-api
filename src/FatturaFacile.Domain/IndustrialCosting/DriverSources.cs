// <copyright file="DriverSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.IndustrialCosting;

/// <summary>Where the quantities of a driver come from.</summary>
public static class DriverSources
{
    /// <summary>Typed in by hand.</summary>
    public const string Manual = "MANUAL";

    /// <summary>Gets all the sources.</summary>
    public static IReadOnlyList<string> All { get; } = [Manual, "MES_MOD061", "WMS_MOD051", "PAYROLL_MOD075", "GL_ACCOUNTS"];
}
