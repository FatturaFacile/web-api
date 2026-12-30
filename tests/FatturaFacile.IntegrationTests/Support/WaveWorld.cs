// <copyright file="WaveWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// What the picking wave HTTP tests work with.
/// </summary>
/// <param name="Tenant">The tenant.</param>
/// <param name="Owner">The owner's e-mail.</param>
/// <param name="Reader">The read-only user's e-mail.</param>
/// <param name="Denied">The e-mail of a user without the module.</param>
/// <param name="Warehouse">The warehouse.</param>
/// <param name="Storage">A storage bin.</param>
/// <param name="Staging">A staging bin.</param>
/// <param name="Shipping">A shipping bin.</param>
/// <param name="Customer">The customer of the orders.</param>
/// <param name="Product">The product of item A, which has stock.</param>
/// <param name="EmptyProduct">The product of item B, which has none.</param>
public sealed record WaveWorld(Guid Tenant, string Owner, string Reader, string Denied, Guid Warehouse, Guid Storage, Guid Staging, Guid Shipping, Guid Customer, Guid Product, Guid EmptyProduct)
{
    /// <summary>Gets the stock item A, which holds the stock of the world.</summary>
    public Guid ItemA { get; init; }

    /// <summary>Gets the lot the stock of item A is in.</summary>
    public Guid ItemALot { get; init; }

    /// <summary>Gets the stock item B, which has no stock.</summary>
    public Guid ItemB { get; init; }
}
