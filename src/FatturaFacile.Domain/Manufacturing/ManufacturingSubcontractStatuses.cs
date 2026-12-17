// <copyright file="ManufacturingSubcontractStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>The statuses of a subcontract order.</summary>
public static class ManufacturingSubcontractStatuses
{
    /// <summary>Components sent, nothing received.</summary>
    public const string Sent = "sent";

    /// <summary>Part of the quantity received.</summary>
    public const string PartiallyReceived = "partially_received";

    /// <summary>The whole quantity received or scrapped.</summary>
    public const string Received = "received";

    /// <summary>Cancelled, components returned.</summary>
    public const string Cancelled = "cancelled";
}
