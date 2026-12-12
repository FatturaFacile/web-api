// <copyright file="WmsScannerDrivers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The kind of capture hardware or software behind a scanning device (Laravel "ScannerDriver").
/// </summary>
public static class WmsScannerDrivers
{
    /// <summary>A Zebra terminal driven through DataWedge.</summary>
    public const string ZebraDatawedge = "zebra_datawedge";

    /// <summary>A Honeywell terminal driven through the Data Collection intents.</summary>
    public const string HoneywellMobility = "honeywell_mobility";

    /// <summary>A Datalogic terminal driven through DecodeWedge.</summary>
    public const string DatalogicSdk = "datalogic_sdk";

    /// <summary>A UHF RFID reader that reads tags in bulk.</summary>
    public const string UhfRfidReader = "uhf_rfid_reader";

    /// <summary>A phone camera.</summary>
    public const string MobileCamera = "mobile_camera";

    /// <summary>A scanner that types like a keyboard.</summary>
    public const string KeyboardWedge = "keyboard_wedge";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [ZebraDatawedge, HoneywellMobility, DatalogicSdk, UhfRfidReader, MobileCamera, KeyboardWedge];
}
