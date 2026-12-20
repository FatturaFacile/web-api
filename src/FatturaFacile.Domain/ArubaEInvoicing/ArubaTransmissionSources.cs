// <copyright file="ArubaTransmissionSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ArubaEInvoicing;

/// <summary>Where a transmission row came from.</summary>
public static class ArubaTransmissionSources
{
    /// <summary>The row was read from the Aruba archive by a synchronization.</summary>
    public const string Sync = "sync";

    /// <summary>The row was created by an upload or by the sending of an invoice.</summary>
    public const string Upload = "upload";

    /// <summary>The row was created by the Aruba webhook.</summary>
    public const string Webhook = "webhook";

    /// <summary>The row was created by the simulator.</summary>
    public const string Simulator = "simulator";
}
