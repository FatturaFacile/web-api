// <copyright file="IntercompanyMirrorRepositories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The records the mirroring reads and writes.
/// </summary>
/// <param name="Links">The transaction links.</param>
/// <param name="PartyLinks">The party links.</param>
/// <param name="Invoices">The issued documents.</param>
public sealed record IntercompanyMirrorRepositories(
    IRepository<IntercompanyTransactionLink> Links,
    IRepository<IntercompanyPartyLink> PartyLinks,
    IRepository<Invoice> Invoices);
