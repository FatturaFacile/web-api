// <copyright file="SupplierComplianceStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The records the compliance screens read and write.</summary>
/// <param name="Suppliers">The suppliers.</param>
/// <param name="Onboardings">The onboardings.</param>
/// <param name="Requirements">The requirements.</param>
/// <param name="Documents">The documents.</param>
/// <param name="Overrides">The overrides.</param>
public sealed record SupplierComplianceStore(
    IRepository<Supplier> Suppliers,
    IRepository<SupplierPortalOnboarding> Onboardings,
    IRepository<SupplierDocumentRequirement> Requirements,
    IRepository<SupplierDocumentSubmission> Documents,
    IRepository<SupplierComplianceOverride> Overrides);
