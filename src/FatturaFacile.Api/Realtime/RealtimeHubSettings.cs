// <copyright file="RealtimeHubSettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Realtime;

/// <summary>
/// Constants of the realtime hub contract.
/// </summary>
public static class RealtimeHubSettings
{
    /// <summary>
    /// The hub route. It lives under "/api" so the SPA dev-server proxy and a same-origin reverse proxy need no extra rule.
    /// </summary>
    public const string Path = "/api/v1/realtime";

    /// <summary>
    /// The endpoint name of the hub; the tenant middleware treats it as a read-only safe route (negotiate is a POST but changes nothing).
    /// </summary>
    public const string EndpointName = "realtime.hub";
}
