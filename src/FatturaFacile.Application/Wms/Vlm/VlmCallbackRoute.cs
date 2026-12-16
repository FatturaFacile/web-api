// <copyright file="VlmCallbackRoute.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Vlm;

/// <summary>
/// Where the gateway of a lift reports back.
/// </summary>
public static class VlmCallbackRoute
{
    /// <summary>Gets the path of the callback of a lift, relative to the host of the API.</summary>
    /// <param name="deviceId">The lift.</param>
    /// <returns>The path.</returns>
    public static string PathOf(Guid deviceId) => "/api/v1/wms/vlm/callbacks/" + deviceId.ToString("D");
}
