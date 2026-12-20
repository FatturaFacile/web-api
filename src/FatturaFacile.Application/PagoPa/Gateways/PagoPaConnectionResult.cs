// <copyright file="PagoPaConnectionResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPa.Gateways;

/// <summary>The outcome of a connection test.</summary>
/// <param name="Reachable">Whether the services answered.</param>
/// <param name="Authenticated">Whether they accepted the credentials.</param>
/// <param name="LatencyMs">The duration of the call, in milliseconds.</param>
/// <param name="Message">The message of the services.</param>
/// <param name="Environment">The environment the services named.</param>
public sealed record PagoPaConnectionResult(bool Reachable, bool Authenticated, int LatencyMs, string Message, string? Environment = null)
{
    /// <summary>Determines whether the services can be used.</summary>
    /// <returns><see langword="true"/> when reachable and authenticated.</returns>
    public bool IsConnected() => Reachable && Authenticated;
}
