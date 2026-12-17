// <copyright file="EdgeErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ManufacturingEdge;

/// <summary>The errors of the edge endpoints.</summary>
public static class EdgeErrors
{
    /// <summary>The gateway is unknown, switched off or the signature is wrong.</summary>
    /// <returns>The error.</returns>
    public static UnauthenticatedException InvalidSignature() => new("mfg_gateway_signature", "Invalid gateway or signature.");

    /// <summary>The signal mapping does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException SignalMapNotFound() => new("mfg_signal_map_not_found", "Signal mapping not found.", parameters: null);
}
