// <copyright file="PartnerRecords.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.MasterData;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.MasterData;

/// <summary>The repositories of the records that make up a partner.</summary>
/// <param name="Contacts">The partners.</param>
/// <param name="Addresses">The addresses.</param>
/// <param name="Persons">The contact persons.</param>
/// <param name="Suppliers">The supplier profiles.</param>
/// <param name="Candidates">The deduplication queue.</param>
/// <param name="Audits">The merge records.</param>
public sealed record PartnerRecords(
    IRepository<Contact> Contacts,
    IRepository<ContactAddress> Addresses,
    IRepository<ContactPerson> Persons,
    IRepository<Supplier> Suppliers,
    IRepository<DuplicateCandidate> Candidates,
    IRepository<PartnerMergeAudit> Audits);
