// <copyright file="SupplierBankChangeStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierMaster;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The tables a bank detail change reads and writes.</summary>
/// <param name="Changes">The requests.</param>
/// <param name="Approvals">The decisions.</param>
/// <param name="Suppliers">The suppliers.</param>
/// <param name="Contacts">The contacts holding the accounts.</param>
/// <param name="Profiles">The registry profiles.</param>
public sealed record SupplierBankChangeStore(
    IRepository<SupplierBankChange> Changes,
    IRepository<SupplierBankChangeApproval> Approvals,
    IRepository<Supplier> Suppliers,
    IRepository<Contact> Contacts,
    IRepository<SupplierMasterProfile> Profiles);
