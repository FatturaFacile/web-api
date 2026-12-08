// <copyright file="EbillGatewayFailures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.SwissEbill.Gateways;

namespace FatturaFacile.Application.SwissEbill.Common;

/// <summary>
/// Turns a gateway failure of a directory request into the 502 of the API.
/// </summary>
public static class EbillGatewayFailures
{
    /// <summary>
    /// Builds the upstream failure.
    /// </summary>
    /// <param name="exception">The gateway failure.</param>
    /// <returns>The exception to throw.</returns>
    public static UpstreamFailureException ToUpstream(EbillGatewayException exception)
    {
        ArgumentNullException.ThrowIfNull(exception);
        return new UpstreamFailureException(exception.IsTransient ? EbillErrors.GatewayUnavailable : EbillErrors.GatewayError, exception.Message);
    }
}
