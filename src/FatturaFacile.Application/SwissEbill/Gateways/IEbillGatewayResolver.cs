// <copyright file="IEbillGatewayResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.SwissEbill.Gateways;

/// <summary>
/// Picks the gateway of a provider.
/// </summary>
public interface IEbillGatewayResolver
{
    /// <summary>
    /// Gets the gateway of a provider.
    /// </summary>
    /// <param name="provider">The provider of the issuer.</param>
    /// <returns>The gateway.</returns>
    /// <exception cref="BusinessRuleViolationException">The sandbox simulator is not allowed by the installation.</exception>
    public IEbillGateway For(string provider);
}
