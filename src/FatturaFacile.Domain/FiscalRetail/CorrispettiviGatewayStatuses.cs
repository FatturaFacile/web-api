// <copyright file="CorrispettiviGatewayStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FiscalRetail;

/// <summary>The transmission states set by this application; a channel may answer with its own final state.</summary>
public static class CorrispettiviGatewayStatuses
{
    /// <summary>Not sent yet.</summary>
    public const string Pending = "pending";

    /// <summary>Claimed by the request that is sending it.</summary>
    public const string Transmitting = "transmitting";

    /// <summary>The last attempt failed.</summary>
    public const string Failed = "failed";

    /// <summary>Recorded locally, nothing left the application.</summary>
    public const string Simulated = "simulated";
}
