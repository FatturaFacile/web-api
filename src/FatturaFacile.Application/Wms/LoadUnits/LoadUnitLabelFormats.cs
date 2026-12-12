// <copyright file="LoadUnitLabelFormats.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// The formats of a load unit label.
/// </summary>
public static class LoadUnitLabelFormats
{
    /// <summary>ZPL program.</summary>
    public const string Zpl = "zpl";

    /// <summary>Printable HTML with the payload and the ZPL program.</summary>
    public const string Html = "html";

    /// <summary>PDF document.</summary>
    public const string Pdf = "pdf";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Zpl, Pdf, Html];
}
