// <copyright file="IntrastatTransmissionStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Intrastat;

/// <summary>The outcomes of a transmission attempt.</summary>
public static class IntrastatTransmissionStatuses
{
    /// <summary>The service accepted the file and gave a protocol.</summary>
    public const string Sent = "sent";

    /// <summary>The file was delivered; the protocol is still to be recorded.</summary>
    public const string Delivered = "delivered";

    /// <summary>The channel could not deliver the file.</summary>
    public const string Failed = "failed";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Sent, Delivered, Failed];
}
