// <copyright file="OaiGatewayTarget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Where and how a call is sent. Holds the token in clear: never log or serialise it.</summary>
/// <param name="Environment">The environment.</param>
/// <param name="Token">The bearer token.</param>
/// <param name="TimeoutSeconds">The timeout.</param>
public sealed record OaiGatewayTarget(string Environment, string Token, int TimeoutSeconds)
{
    /// <inheritdoc/>
    public override string ToString() => Environment;
}
