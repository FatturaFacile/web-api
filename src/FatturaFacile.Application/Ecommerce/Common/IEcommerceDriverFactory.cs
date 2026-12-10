// <copyright file="IEcommerceDriverFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ecommerce.Common;

/// <summary>
/// Resolves the driver of a channel from its platform.
/// </summary>
public interface IEcommerceDriverFactory
{
    /// <summary>Creates the driver of a channel.</summary>
    /// <param name="context">The channel with its revealed credentials.</param>
    /// <returns>The driver.</returns>
    /// <exception cref="EcommerceException">No driver is registered for the platform.</exception>
    public IEcommerceDriver Create(EcommerceChannelContext context);
}
