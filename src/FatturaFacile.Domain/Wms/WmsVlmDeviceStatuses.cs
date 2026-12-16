// <copyright file="WmsVlmDeviceStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// What the last contact with the gateway of a lift said (Laravel "VlmDeviceStatus").
/// </summary>
public static class WmsVlmDeviceStatuses
{
    /// <summary>The gateway does not answer, or was never reached.</summary>
    public const string Offline = "offline";

    /// <summary>The gateway answers and no request is open.</summary>
    public const string Idle = "idle";

    /// <summary>The gateway answers and a request is open.</summary>
    public const string Busy = "busy";

    /// <summary>The last request failed at the gateway.</summary>
    public const string Error = "error";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Offline, Idle, Busy, Error];
}
