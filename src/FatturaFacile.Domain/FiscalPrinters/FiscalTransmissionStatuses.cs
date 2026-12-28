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

    /// <summary>Gets every state.</summary>
    public static IReadOnlyList<string> All { get; } = [Pending, Sent, Simulated, Failed];
}
