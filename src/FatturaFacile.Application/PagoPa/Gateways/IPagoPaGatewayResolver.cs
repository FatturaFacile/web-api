// <copyright file="IPagoPaGatewayResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.PagoPa.Gateways;

/// <summary>Picks the gateway of a provider.</summary>
public interface IPagoPaGatewayResolver
{
    /// <summary>Gets the gateway of a provider.</summary>
    /// <param name="provider">The provider of the configuration.</param>
    /// <returns>The gateway.</returns>
    /// <exception cref="BusinessRuleViolationException">The sandbox is not allowed by the installation.</exception>
    public IPagoPaGateway For(string provider);
}
