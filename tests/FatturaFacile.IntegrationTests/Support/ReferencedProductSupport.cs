// <copyright file="ReferencedProductSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Products for the tests that only need a product they can refer to.</summary>
public static class ReferencedProductSupport
{
    /// <summary>Adds a product of the global catalogue, which every tenant of the test sees.</summary>
    /// <param name="factory">The factory.</param>
    /// <returns>The product identifier.</returns>
    public static Task<Guid> AddReferencedProductAsync(this ApiFactory factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.AddProductAsync(tenantId: null, "REF-" + Guid.NewGuid().ToString("N"));
    }
}
