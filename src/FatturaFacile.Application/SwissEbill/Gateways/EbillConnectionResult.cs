// <copyright file="EbillConnectionResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissEbill.Gateways;

/// <summary>
/// The outcome of a connection test.
/// </summary>
/// <param name="Reachable">Whether the gateway answered.</param>
/// <param name="Authenticated">Whether it accepted the credentials.</param>
/// <param name="LatencyMs">The duration of the call, in milliseconds.</param>
/// <param name="Message">The message of the gateway.</param>
/// <param name="Environment">The environment named by the gateway.</param>
public sealed record EbillConnectionResult(bool Reachable, bool Authenticated, int LatencyMs, string Message, string? Environment = null)
{
    /// <summary>
    /// Determines whether the gateway can be used.
    /// </summary>
    /// <returns><see langword="true"/> when reachable and authenticated.</returns>
    public bool IsConnected() => Reachable && Authenticated;
}
