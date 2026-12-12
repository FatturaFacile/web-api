// <copyright file="F24Sections.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>The sections of the Modello F24.</summary>
public static class F24Sections
{
    /// <summary>State taxes.</summary>
    public const string Erario = "erario";

    /// <summary>Social security.</summary>
    public const string Inps = "inps";

    /// <summary>Regional taxes.</summary>
    public const string Regioni = "regioni";

    /// <summary>Property and local taxes.</summary>
    public const string Imu = "imu";

    /// <summary>Accident insurance.</summary>
    public const string Inail = "inail";

    /// <summary>Gets every value, in the order of the form.</summary>
    public static IReadOnlyList<string> All { get; } = [Erario, Inps, Regioni, Imu, Inail];
}
