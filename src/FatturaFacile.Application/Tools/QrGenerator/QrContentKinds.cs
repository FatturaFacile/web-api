// <copyright file="QrContentKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.QrGenerator;

/// <summary>What a generated QR code holds.</summary>
public static class QrContentKinds
{
    /// <summary>A web address.</summary>
    public const string Web = "url";

    /// <summary>Free text.</summary>
    public const string Text = "text";

    /// <summary>The access to a wireless network.</summary>
    public const string Wifi = "wifi";

    /// <summary>An e-mail to write.</summary>
    public const string Email = "email";

    /// <summary>A telephone number to call.</summary>
    public const string Phone = "phone";

    /// <summary>A text message to write.</summary>
    public const string Sms = "sms";

    /// <summary>A SEPA credit transfer in euro (EPC069-12, "GiroCode").</summary>
    public const string Epc = "epc";

    /// <summary>Gets every kind.</summary>
    public static IReadOnlyList<string> All { get; } = [Web, Text, Wifi, Email, Phone, Sms, Epc];
}
