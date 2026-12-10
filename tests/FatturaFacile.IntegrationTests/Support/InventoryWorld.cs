// <copyright file="InventoryWorld.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The tenants and users of an inventory scenario.
/// </summary>
/// <param name="Tenant">The active tenant.</param>
/// <param name="Foreign">Another tenant, whose rows must stay invisible.</param>
/// <param name="OwnerEmail">The owner of the tenant.</param>
/// <param name="DeniedEmail">A member with the inventory module denied.</param>
/// <param name="ReaderEmail">A read-only accountant.</param>
public sealed record InventoryWorld(Guid Tenant, Guid Foreign, string OwnerEmail, string DeniedEmail, string ReaderEmail);
