// <copyright file="VendorRatingStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The records of the vendor rating.</summary>
/// <param name="Suppliers">The suppliers.</param>
/// <param name="Profiles">The rating profiles.</param>
/// <param name="Snapshots">The ratings.</param>
public sealed record VendorRatingStore(IRepository<Supplier> Suppliers, IRepository<VendorRatingProfile> Profiles, IRepository<VendorRatingSnapshot> Snapshots);
