// <copyright file="SupplierSelfServiceStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The repositories of the supplier self-service.</summary>
/// <param name="Contacts">The contacts.</param>
/// <param name="Onboardings">The onboardings.</param>
/// <param name="Documents">The documents.</param>
/// <param name="Changes">The change requests.</param>
public sealed record SupplierSelfServiceStore(
    IRepository<Contact> Contacts,
    IRepository<SupplierPortalOnboarding> Onboardings,
    IRepository<SupplierDocumentSubmission> Documents,
    IRepository<SupplierProfileChange> Changes);
