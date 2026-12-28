// <copyright file="FiscalTransmissionStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FiscalPrinters;

/// <summary>The delivery states of a fiscal document.</summary>
public static class FiscalTransmissionStatuses
{
    /// <summary>Recorded; the device has not confirmed it.</summary>
    public const string Pending = "Pending";

    /// <summary>Printed by the device.</summary>
    public const string Sent = "Sent";

    /// <summary>Answered by the simulator; nothing was printed.</summary>
    public const string Simulated = "Simulated";

    /// <summary>Certainly not printed.</summary>
    public const string Failed = "Failed";

    /// <summary>A closure handed to the tax authority.</summary>
    public const string Transmitted = "Transmitted";

    /// <summary>A closure the tax authority accepted.</summary>
    public const string Accepted = "Accepted";

    /// <summary>A closure the tax authority refused.</summary>
    public const string Rejected = "Rejected";

    /// <summary>Gets every state of a receipt; a closure uses Pending, Transmitted, Accepted and Rejected.</summary>
    public static IReadOnlyList<string> All { get; } = [Pending, Sent, Simulated, Failed];
}
