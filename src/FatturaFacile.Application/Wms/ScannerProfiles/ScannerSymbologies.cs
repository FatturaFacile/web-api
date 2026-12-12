// <copyright file="ScannerSymbologies.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.ScannerProfiles;

/// <summary>
/// The symbologies a scanner profile can enable and the DataWedge decoder parameter that enables each (Laravel
/// "ScannerProvisioningBuilder::DATAWEDGE_DECODERS").
/// </summary>
public static class ScannerSymbologies
{
    /// <summary>Gets the canonical symbology names with their DataWedge decoder parameter, in the order of the payload.</summary>
    public static IReadOnlyList<KeyValuePair<string, string>> Decoders { get; } =
    [
        new("ean13", "decoder_ean13"),
        new("ean8", "decoder_ean8"),
        new("upca", "decoder_upca"),
        new("upce", "decoder_upce0"),
        new("code128", "decoder_code128"),
        new("gs1_128", "decoder_code128"),
        new("code39", "decoder_code39"),
        new("code93", "decoder_code93"),
        new("itf14", "decoder_i2of5"),
        new("gs1_databar", "decoder_gs1_databar"),
        new("datamatrix", "decoder_datamatrix"),
        new("gs1_datamatrix", "decoder_datamatrix"),
        new("qr", "decoder_qrcode"),
        new("pdf417", "decoder_pdf417"),
        new("aztec", "decoder_aztec"),
    ];

    /// <summary>Gets the symbologies a device scans when its profile names none.</summary>
    public static IReadOnlyList<string> Defaults { get; } = ["ean13", "ean8", "upca", "code128", "gs1_128", "itf14", "datamatrix", "gs1_datamatrix", "qr"];

    /// <summary>Gets every accepted symbology name.</summary>
    public static IReadOnlyList<string> All { get; } = [.. Decoders.Select(d => d.Key)];
}
