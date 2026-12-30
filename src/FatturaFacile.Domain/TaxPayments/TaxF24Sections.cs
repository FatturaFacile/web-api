// <copyright file="TaxF24Sections.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.TaxPayments;

/// <summary>The sections of the Modello F24.</summary>
public static class TaxF24Sections
{
    /// <summary>Erario.</summary>
    public const string Erario = "erario";

    /// <summary>INPS.</summary>
    public const string Inps = "inps";

    /// <summary>Regions.</summary>
    public const string Regioni = "regioni";

    /// <summary>IMU and other local taxes.</summary>
    public const string ImuAndLocalTaxes = "imu_local";

    /// <summary>INAIL.</summary>
    public const string Inail = "inail";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Erario, Inps, Regioni, ImuAndLocalTaxes, Inail];
}
