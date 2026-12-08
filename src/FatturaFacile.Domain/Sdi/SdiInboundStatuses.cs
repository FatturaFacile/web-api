// <copyright file="SdiInboundStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sdi;

/// <summary>
/// The statuses of an inbound SDI log.
/// </summary>
public static class SdiInboundStatuses
{
    /// <summary>Stored, not yet processed.</summary>
    public const string Received = "received";

    /// <summary>Applied.</summary>
    public const string Processed = "processed";

    /// <summary>Kept aside because it could not be read or trusted.</summary>
    public const string Quarantined = "quarantined";
}
