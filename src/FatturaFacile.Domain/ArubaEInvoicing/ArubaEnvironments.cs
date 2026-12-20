// <copyright file="ArubaEnvironments.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ArubaEInvoicing;

/// <summary>The environments of the Aruba e-invoicing service.</summary>
public static class ArubaEnvironments
{
    /// <summary>The demo environment: nothing reaches the SDI.</summary>
    public const string Demo = "demo";

    /// <summary>The production environment.</summary>
    public const string Production = "production";

    /// <summary>Gets every environment.</summary>
    public static IReadOnlyList<string> All { get; } = [Demo, Production];
}
